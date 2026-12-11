using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GaiasRemedy
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button continueButton;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button quitButton;

        private void Awake()
        {
            continueButton.onClick.AddListener(Continue);
            newGameButton.onClick.AddListener(NewGame);
            quitButton.onClick.AddListener(Quit);
        }

        private void Start()
        {
            bool hasSave = SaveSystem.TryRead(out _);
            continueButton.interactable = hasSave;

            if (EventSystem.current != null)
                MenuSelection.Select(hasSave ? continueButton.gameObject : newGameButton.gameObject);
        }

        private void Continue()
        {
            if (GameManager.Instance != null && GameManager.Instance.ContinueGame())
                return;

            continueButton.interactable = false;
            MenuSelection.Select(newGameButton.gameObject);
        }

        private void NewGame()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.StartNewGame();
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
