using UnityEngine;

namespace XRLumina.Unity.Configuration
{
    [CreateAssetMenu(fileName = "XRLuminaInteractionSettings", menuName = "XRLumina/Interaction Settings")]
    public sealed class XRLuminaInteractionSettings : ScriptableObject
    {
        [SerializeField] private XRLuminaCaptureSettings captureSettings;
        [SerializeField, Min(1)] private int framesPerSecond = 5;
        [SerializeField, Range(0f, 1f)] private float joystickDeadzone = 0.5f;
        [SerializeField] private LayerMask interactionLayerMask = ~0;
        [SerializeField, Min(0f)] private float interactionMaxDistance = 100f;
        [SerializeField, Min(1)] private int heuristicCaptureWidth = 1280;
        [SerializeField, Min(1)] private int heuristicCaptureHeight = 720;

        public XRLuminaCaptureSettings CaptureSettings => captureSettings;
        public int FramesPerSecond => framesPerSecond;
        public float JoystickDeadzone => joystickDeadzone;
        public LayerMask InteractionLayerMask => interactionLayerMask;
        public float InteractionMaxDistance => interactionMaxDistance;
        public int HeuristicCaptureWidth => heuristicCaptureWidth;
        public int HeuristicCaptureHeight => heuristicCaptureHeight;
    }
}
