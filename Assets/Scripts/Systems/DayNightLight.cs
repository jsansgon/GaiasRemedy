using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GaiasRemedy
{
    [RequireComponent(typeof(Light2D))]
    public class DayNightLight : MonoBehaviour
    {
        [SerializeField] private AnimationCurve intensityByHour = new AnimationCurve(
            new Keyframe(0f, 0.45f), new Keyframe(5f, 0.45f), new Keyframe(7f, 1f),
            new Keyframe(18f, 1f), new Keyframe(19.5f, 0.85f), new Keyframe(21f, 0.45f), new Keyframe(24f, 0.45f));
        [SerializeField] private Gradient colorByTime = DefaultGradient();
        [SerializeField] private float blendSeconds = 1f;

        private Light2D globalLight;
        private float targetIntensity;
        private Color targetColor;
        private bool hasTarget;

        private void Awake() => globalLight = GetComponent<Light2D>();

        private void OnEnable() => GameEvents.ClockChanged += OnClockChanged;

        private void OnDisable() => GameEvents.ClockChanged -= OnClockChanged;

        private void Start()
        {
            GameManager manager = GameManager.Instance;
            if (manager != null && !hasTarget)
                SetTarget(manager.DayCycle.CurrentMinuteOfDay(), true);
        }

        private void Update()
        {
            if (!hasTarget)
                return;

            float t = 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(0.01f, blendSeconds));
            globalLight.intensity = Mathf.Lerp(globalLight.intensity, targetIntensity, t);
            globalLight.color = Color.Lerp(globalLight.color, targetColor, t);
        }

        private void OnClockChanged(int day, int minuteOfDay) => SetTarget(minuteOfDay, !hasTarget);

        private void SetTarget(int minuteOfDay, bool snap)
        {
            float hour = minuteOfDay / 60f;
            targetIntensity = intensityByHour.Evaluate(hour);
            targetColor = colorByTime.Evaluate(hour / 24f);
            hasTarget = true;

            if (snap)
            {
                globalLight.intensity = targetIntensity;
                globalLight.color = targetColor;
            }
        }

        private static Gradient DefaultGradient()
        {
            UnityEngine.Color day = Color.white;
            UnityEngine.Color night = new Color(0.55f, 0.62f, 0.95f);
            UnityEngine.Color dusk = new Color(1f, 0.78f, 0.62f);
            
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(night, 5f / 24f),
                    new GradientColorKey(day, 7f / 24f),
                    new GradientColorKey(day, 18f / 24f),
                    new GradientColorKey(dusk, 19.5f / 24f),
                    new GradientColorKey(night, 21f / 24f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return gradient;
        }
    }
}