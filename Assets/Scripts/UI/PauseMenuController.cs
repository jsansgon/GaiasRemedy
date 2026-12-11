using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace GaiasRemedy
{
    public class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button saveButton;
        [SerializeField] private Image statusTextFrame;
        [SerializeField] private TMP_Text statusText;


        private InputAction pauseAction;
        private Coroutine clearStatusRoutine;

        public bool IsPaused { get; private set; }

        private void Awake()
        {
            panel.SetActive(false);
            resumeButton.onClick.AddListener(Resume);
            mainMenuButton.onClick.AddListener(GoToMainMenu);
            if (quitButton != null)
                quitButton.onClick.AddListener(Quit);

            if (saveButton != null)
                saveButton.onClick.AddListener(SaveFromMenu);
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
            ClearStatus();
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
            ClearStatus();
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
        private void SaveFromMenu()
        {
            bool saved = GameManager.Instance.SaveGame();
            SetStatus(saved ? "Game saved" : "Could not save");
        }

        private IEnumerator ClearStatusAfterDelay()
        {
            yield return new WaitForSecondsRealtime(1f);
            ClearStatus();
            clearStatusRoutine = null;
        }

        private void SetStatus(string message)
        {
            if (statusText != null && statusTextFrame != null && !statusTextFrame.enabled)
            {
                statusTextFrame.enabled = true;
                statusText.text = message;

                if (clearStatusRoutine != null)
                    StopCoroutine(clearStatusRoutine);

                clearStatusRoutine = StartCoroutine(ClearStatusAfterDelay());
            }
        }

        private void ClearStatus()
        {
            statusText.text = "";
            statusTextFrame.enabled = false;
        }
    }
}
