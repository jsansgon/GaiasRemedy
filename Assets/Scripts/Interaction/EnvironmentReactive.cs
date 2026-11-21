using System.Collections;
using UnityEngine;

namespace GaiasRemedy
{
    public class EnvironmentReactive : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite healthySprite;
        [SerializeField] private Sprite degradedSprite;
        [SerializeField, Range(0f, 1f)] private float threshold = 1f;
        [SerializeField] private Vector2 changeDelay = new Vector2(0.5f, 10f);

        private bool? showingDegraded;
        private Coroutine pendingChange;

        private void Reset() => spriteRenderer = GetComponent<SpriteRenderer>();

        private void OnEnable() => GameEvents.DegradationChanged += OnDegradationChanged;

        private void OnDisable()
        {
            GameEvents.DegradationChanged -= OnDegradationChanged;
            pendingChange = null;
        }

        private void Start()
        {
            if (GameManager.Instance != null)
                Show(GameManager.Instance.State.degradation >= threshold);
        }

        private void OnDegradationChanged(float degradation)
        {
            bool degraded = degradation >= threshold;
            if (pendingChange != null)
            {
                StopCoroutine(pendingChange);
                pendingChange = null;
            }
            if (showingDegraded == degraded)
                return;
            if (showingDegraded == null || !isActiveAndEnabled)
            {
                Show(degraded);
                return;
            }
            pendingChange = StartCoroutine(ShowAfterDelay(degraded));
        }

        private IEnumerator ShowAfterDelay(bool degraded)
        {
            yield return new WaitForSeconds(Random.Range(changeDelay.x, changeDelay.y));
            pendingChange = null;
            Show(degraded);
        }

        private void Show(bool degraded)
        {
            showingDegraded = degraded;
            if (spriteRenderer != null)
                spriteRenderer.sprite = degraded ? degradedSprite : healthySprite;
        }
    }
}