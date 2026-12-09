using UnityEngine;
using UnityEngine.SceneManagement;

using XRLumina.Unity.Components.Client;

namespace XRLumina.Sample.Components.Targets
{
    /// <summary>
    /// 상호작용 시 상대편 씬을 열고 그 씬의 이동 박스로 플레이어를 보낸다.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class XRLuminaSampleScenePortal : MonoBehaviour
    {
        [SerializeField] private string destinationScene;

        private static string _pendingScene;

        /// <summary>
        /// 도메인 리로드를 생략하는 플레이 세션에서도 이전 이동 요청을 초기화한다.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetTransition()
        {
            _pendingScene = null;
        }

        /// <summary>
        /// 플레이어가 이동 박스에 겹쳐 있는 동안에도 상호작용 대상을 판별한다.
        /// </summary>
        internal bool Overlaps(CharacterController player)
        {
            var box = GetComponent<BoxCollider>();
            return isActiveAndEnabled && box.enabled && player.enabled
                && Physics.ComputePenetration(box, transform.position, transform.rotation,
                    player, player.transform.position, player.transform.rotation, out _, out _);
        }

        /// <summary>
        /// 다른 씬에서 도착한 경우에만 이 박스의 월드 위치를 한 번 사용한다.
        /// </summary>
        internal bool TryConsumeArrival(out Vector3 position)
        {
            position = transform.position;
            if (_pendingScene != gameObject.scene.name)
            {
                return false;
            }
            _pendingScene = null;
            return true;
        }

        /// <summary>
        /// 입력을 받은 시점에 현재 맵 방문을 닫고 대상 씬을 로드한다.
        /// </summary>
        public void Interact()
        {
            if (_pendingScene != null || destinationScene == gameObject.scene.name)
            {
                return;
            }
            if (string.IsNullOrEmpty(destinationScene) || !Application.CanStreamedLevelBeLoaded(destinationScene))
            {
                Debug.LogWarning($"[XRLumina.Sample] 빌드 목록에서 이동할 씬을 찾을 수 없습니다. {destinationScene}", this);
                return;
            }

            var destination = destinationScene;
            var operation = SceneManager.LoadSceneAsync(destination, LoadSceneMode.Single);
            if (operation == null)
            {
                return;
            }
            _pendingScene = destination;
            operation.completed += _ =>
            {
                if (_pendingScene == destination)
                {
                    _pendingScene = null;
                }
            };
            XRLuminaClientController.Instance?.BeginMapTransition();
        }
    }
}
