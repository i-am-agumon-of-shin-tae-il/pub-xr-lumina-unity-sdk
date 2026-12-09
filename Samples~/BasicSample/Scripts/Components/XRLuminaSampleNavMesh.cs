using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using XRLumina.Unity.Components.Client;

namespace XRLumina.Sample.Components
{
    /// <summary>
    /// 샘플 씬의 현재 지형에서 실행 시 NavMesh를 생성한다.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(NavMeshSurface))]
    public sealed class XRLuminaSampleNavMesh : MonoBehaviour
    {
        private XRLuminaClientController _client;
        private bool _registered;

        /// <summary>
        /// 씬의 이동 영역을 생성한 뒤 현재 맵의 지형을 SDK에 등록한다.
        /// </summary>
        private void Start()
        {
            GetComponent<NavMeshSurface>().BuildNavMesh();
            _client = XRLuminaClientController.Instance;
            if (_client == null || _client.Client == null)
            {
                return;
            }
            var scene = gameObject.scene;
            var mapId = string.IsNullOrEmpty(scene.path) ? scene.name : scene.path;
            var mesh = NavMesh.CalculateTriangulation();
            _registered = true;
            if (!_client.SetMapReady(mapId, scene.name, mesh.vertices, mesh.indices))
            {
                Debug.LogWarning("[XRLumina] 샘플 맵을 공용 코어에 등록하지 못했습니다.", this);
            }
        }

        /// <summary>
        /// 씬을 내릴 때 현재 방문을 닫는다.
        /// </summary>
        private void OnDestroy()
        {
            if (_registered && _client != null)
            {
                _client.BeginMapTransition();
            }
            _registered = false;
        }
    }
}
