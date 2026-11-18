using TMPro;
using UnityEngine;

namespace GaiasRemedy
{
    public class ThoughtBubbleUI : MonoBehaviour
    {
        [SerializeField] private RectTransform bubble;
        [SerializeField] private TMP_Text text;
        [SerializeField] private Vector3 worldOffset = new Vector3(0f, 1.6f, 0f);
        [SerializeField] private float baseSeconds = 2.5f;
        [SerializeField] private float secondsPerCharacter = 0.045f;

        private Transform player;
        private float hideAt;

        private void Awake() => bubble.gameObject.SetActive(false);

        private void OnEnable()
        {
            GameEvents.ThoughtRequested += Show;
            GameEvents.SceneReady += OnSceneReady;
            GameEvents.EndingTriggered += OnEndingTriggered;
            GameEvents.DialogueRequested += OnDialogueRequested;
        }

        private void OnDisable()
        {
            GameEvents.ThoughtRequested -= Show;
            GameEvents.SceneReady -= OnSceneReady;
            GameEvents.EndingTriggered -= OnEndingTriggered;
            GameEvents.DialogueRequested -= OnDialogueRequested;
        }

        private void OnSceneReady(bool isGameplay)
        {
            Hide();
            GameObject found = isGameplay ? GameObject.FindWithTag("Player") : null;
            player = found != null ? found.transform : null;
        }

        private void OnEndingTriggered(EndingType _) => Hide();

        private void OnDialogueRequested(DialogueRequest _) => Hide();

        private void Show(string thought)
        {
            if (player == null)
            {
                GameObject found = GameObject.FindWithTag("Player");
                player = found != null ? found.transform : null;
            }

            text.text = thought;
            hideAt = Time.unscaledTime + baseSeconds + thought.Length * secondsPerCharacter;
            bubble.gameObject.SetActive(true);
            Follow();
        }

        private void Hide() => bubble.gameObject.SetActive(false);

        private void LateUpdate()
        {
            if (!bubble.gameObject.activeSelf)
                return;

            if (Time.unscaledTime >= hideAt || player == null)
            {
                Hide();
                return;
            }
            Follow();
        }

        private void Follow()
        {
            Camera cam = Camera.main;
            if (cam == null || player == null)
                return;

            Vector3 screen = cam.WorldToScreenPoint(player.position + worldOffset);
            bubble.position = new Vector3(Mathf.Round(screen.x), Mathf.Round(screen.y), 0f);
        }
    }
}
