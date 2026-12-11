using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GaiasRemedy
{
    public class EnvironmentController : MonoBehaviour
    {
        [SerializeField] private Volume globalVolume;
        [SerializeField] private float healthySaturation = 5f;
        [SerializeField] private float degradedSaturation = -35f;
        [SerializeField] private float transitionSeconds = 8f;

        private ColorAdjustments colorAdjustments;
        private float fromSaturation;
        private float targetSaturation;
        private float currentSaturation;
        private float transitionProgress = 1f;

        public float CurrentSaturation => currentSaturation;

        private void Awake()
        {
            if (globalVolume == null || !globalVolume.profile.TryGet(out colorAdjustments))
            {
                Debug.LogError("EnvironmentController needs a global Volume with a Color Adjustments override.");
                return;
            }

            colorAdjustments.saturation.overrideState = true;
            Snap(0f);
        }

        private void OnEnable()
        {
            GameEvents.DegradationChanged += OnDegradationChanged;
            GameEvents.NewGameStarted += OnNewGameStarted;
        }

        private void OnDisable()
        {
            GameEvents.DegradationChanged -= OnDegradationChanged;
            GameEvents.NewGameStarted -= OnNewGameStarted;
        }

        public float SaturationFor(float degradation)
        {
            return Mathf.Lerp(healthySaturation, degradedSaturation, Mathf.Clamp01(degradation));
        }

        public void SnapToDegradation(float degradation) => Snap(degradation);

        private void OnNewGameStarted() => Snap(0f);

        private void OnDegradationChanged(float degradation)
        {
            float target = SaturationFor(degradation);
            if (Mathf.Approximately(target, targetSaturation))
                return;

            fromSaturation = currentSaturation;
            targetSaturation = target;
            transitionProgress = 0f;
        }

        private void Snap(float degradation)
        {
            currentSaturation = targetSaturation = fromSaturation = SaturationFor(degradation);
            transitionProgress = 1f;
            Apply();
        }

        private void Update()
        {
            if (transitionProgress >= 1f)
                return;

            transitionProgress = transitionSeconds <= 0f
                ? 1f
                : Mathf.Min(1f, transitionProgress + Time.unscaledDeltaTime / transitionSeconds);

            currentSaturation = Mathf.Lerp(fromSaturation, targetSaturation, Mathf.SmoothStep(0f, 1f, transitionProgress));
            Apply();
        }

        private void Apply()
        {
            if (colorAdjustments != null)
                colorAdjustments.saturation.value = currentSaturation;
        }
    }
}
