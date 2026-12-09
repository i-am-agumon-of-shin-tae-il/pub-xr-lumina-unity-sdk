using UnityEngine;

namespace XRLumina.Unity.Configuration
{
    [CreateAssetMenu(fileName = "XRLuminaCaptureSettings", menuName = "XRLumina/Capture Settings")]
    public sealed class XRLuminaCaptureSettings : ScriptableObject
    {
        [SerializeField] private float stationaryDurationSeconds = 3f;
        [SerializeField] private float stationaryMovementThreshold = 0.15f;
        [SerializeField] private float yawWindowSeconds = 5f;
        [SerializeField] private int yawRequiredReversals = 3;
        [SerializeField] private float yawMinimumSwingDegrees = 30f;
        [SerializeField] private float interactionWindowSeconds = 5f;
        [SerializeField] private int interactionRequiredCount = 3;
        [SerializeField] private int gazeStationaryDurationMs = 1000;
        [SerializeField] private float gazeMovementThresholdMeters = 0.05f;

        public float StationaryDurationSeconds => stationaryDurationSeconds;
        public float StationaryMovementThreshold => stationaryMovementThreshold;
        public float YawWindowSeconds => yawWindowSeconds;
        public int YawRequiredReversals => yawRequiredReversals;
        public float YawMinimumSwingDegrees => yawMinimumSwingDegrees;
        public float InteractionWindowSeconds => interactionWindowSeconds;
        public int InteractionRequiredCount => interactionRequiredCount;
        public int GazeStationaryDurationMs => gazeStationaryDurationMs;
        public float GazeMovementThresholdMeters => gazeMovementThresholdMeters;
    }
}
