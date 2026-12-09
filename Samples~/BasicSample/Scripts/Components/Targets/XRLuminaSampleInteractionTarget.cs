using System;
using System.Collections;

using UnityEngine;

using XRLumina.Unity.Components.Client;

using ControllerInput = XRLumina.Core.Models.ControllerInput;
using EventKind = XRLumina.Core.Models.EventKind;

namespace XRLumina.Sample.Components.Targets
{
    /// <summary>
    /// 샘플 씬의 타깃 선택을 SDK 인터랙션 이벤트 기록으로 연결한다.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class XRLuminaSampleInteractionTarget : MonoBehaviour
    {
        [SerializeField] private EventKind interactionType;
        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private float feedbackDuration = 0.1f;
        [SerializeField] private string eventLogUuid = "";

        private Coroutine _feedbackCoroutine;
        private Vector3 _baseScale;
        private TextMesh _label;
        private Camera _labelCamera;

        /// <summary>
        /// 시각 피드백에 사용할 Renderer를 준비한다.
        /// </summary>
        private void Awake()
        {
            _baseScale = transform.localScale;
            if (targetRenderer == null)
            {
                targetRenderer = GetComponent<Renderer>();
            }
            _label = GetComponentInChildren<TextMesh>(true);
        }

        /// <summary>
        /// SDK 연결과 이벤트 로그에 필요한 타깃 UUID를 확인한다.
        /// </summary>
        private void Start()
        {
            var client = XRLuminaClientController.Instance;
            if (client == null)
            {
                Debug.LogWarning("[XRLumina.Sample] 씬의 XRLuminaClient 프리팹에 Client Options를 연결해 주세요.", this);
            }
            else if (client.EventLogEnabled && !Guid.TryParseExact(eventLogUuid?.Trim(), "D", out _))
            {
                Debug.LogWarning("[XRLumina.Sample] 이 타깃의 Event Log Uuid에 이벤트 UUID를 입력해 주세요.", this);
            }
        }

        /// <summary>
        /// 타깃 라벨이 플레이어 카메라를 향하면서 수직 방향을 유지하도록 회전한다.
        /// </summary>
        private void LateUpdate()
        {
            if (_label == null)
            {
                return;
            }
            if (_labelCamera == null)
            {
                _labelCamera = Camera.main;
            }
            if (_labelCamera == null)
            {
                return;
            }

            Vector3 direction = _label.transform.position - _labelCamera.transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude <= 0.0001f)
            {
                return;
            }
            _label.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        }

        /// <summary>
        /// 타깃 상호작용과 이벤트 로그를 기록하고 시각 피드백을 표시한다.
        /// </summary>
        public void Interact()
        {
            XRLuminaClientController.Instance?.RecordInteractionEvent(
                interactionType,
                gameObject,
                ControllerInput.Interact);
            RecordEventLog();
            if (_feedbackCoroutine != null)
            {
                StopCoroutine(_feedbackCoroutine);
            }
            transform.localScale = _baseScale;
            _feedbackCoroutine = StartCoroutine(ShowFeedback());
        }

        /// <summary>
        /// 타깃에 설정한 이벤트 UUID로 증가량 1을 기록한다.
        /// </summary>
        private void RecordEventLog()
        {
            var client = XRLuminaClientController.Instance;
            if (client != null && client.EventLogEnabled)
            {
                client.EventLog(eventLogUuid, 1);
            }
        }

        /// <summary>
        /// 선택된 타깃의 크기를 잠시 키워 입력 성공을 표시한다.
        /// </summary>
        private IEnumerator ShowFeedback()
        {
            transform.localScale = _baseScale * 1.12f;
            yield return new WaitForSeconds(feedbackDuration);
            transform.localScale = _baseScale;
            _feedbackCoroutine = null;
        }

        /// <summary>
        /// 타깃이 비활성화될 때 시각 피드백 스케일을 원래 크기로 복원한다.
        /// </summary>
        private void OnDisable()
        {
            if (_feedbackCoroutine != null)
            {
                StopCoroutine(_feedbackCoroutine);
                _feedbackCoroutine = null;
            }
            transform.localScale = _baseScale;
        }
    }
}
