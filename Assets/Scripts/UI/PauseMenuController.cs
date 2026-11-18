using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GaiasRemedy
{
    public class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button quitButton;

        private InputAction pauseAction;

        public bool IsPaused { get; private set; }

        private void Awake()
        {
            panel.SetActive(false);
            resumeButton.onClick.AddListener(Resume);
            mainMenuButton.onClick.AddListener(GoToMainMenu);
            if (quitButton != null)
                quitButton.onClick.AddListener(Quit);
        }

        private void Start()
        {
            if (GameManager.Instance != null && GameManager.Instance.Input != null)
                pauseAction = GameManager.Instance.Input.FindAction("Gameplay/Pause", true);
        }

        private void OnEnable() => GameEvents.SceneReady += OnSceneReady;

        private void OnDisable() => GameEvents.SceneReady -= OnSceneReady;

        private void OnSceneReady(bool _)
        {
            IsPaused = false;
            panel.SetActive(false);
        }

        private void Update()
        {
            if (pauseAction == null || !pauseAction.WasPressedThisFrame())
                return;

            if (IsPaused)
            {
                Resume();
                return;
            }

            GameManager manager = GameManager.Instance;
            if (manager.InGameplay && !manager.IsTimePaused)
                Pause();
        }

        private void Pause()
        {
            IsPaused = true;
            GameManager.Instance.PushPause();
            Time.timeScale = 0f;
            panel.SetActive(true);
            if (EventSystem.current != null)
                MenuSelection.Select(resumeButton.gameObject);
        }

        public void Resume()
        {
            if (!IsPaused)
                return;

            IsPaused = false;
            Time.timeScale = 1f;
            panel.SetActive(false);
            if (EventSystem.current != null)
                MenuSelection.Clear();
            GameManager.Instance.PopPause();
        }

        private void GoToMainMenu()
        {
            Resume();
            GameManager.Instance.ReturnToMainMenu();
        }

        private void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
