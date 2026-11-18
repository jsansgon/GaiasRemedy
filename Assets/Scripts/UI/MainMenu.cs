using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GaiasRemedy
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button quitButton;

        private void Awake()
        {
            newGameButton.onClick.AddListener(NewGame);
            quitButton.onClick.AddListener(Quit);
        }

        private void Start()
        {
            if (EventSystem.current != null)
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
