using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GaiasRemedy
{
    public class IntroSequenceController : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text narrationText;
        [SerializeField] private TMP_Text advanceHint;
        [SerializeField]
        private string[] cards =
        {
            "Mother is getting weaker. I have to find a way to help her.",
            "I found an old book of remedies, hidden among her things.",
            "One recipe describes a potion made from two sacred plants.",
            "I have seven days to find them. I can't waste any time."
        };

        private GameManager manager;
        private InputAction interactAction;
        private int cardIndex;
        private bool isPlaying;

        private void Start()
        {
            panel.SetActive(false);
            manager = GameManager.Instance;

            if (manager == null || SceneManager.GetActiveScene().name != SceneNames.GaiasHouse
                || !manager.ConsumeIntroPending())
                return;

            interactAction = manager.Input != null
                ? manager.Input.FindAction("Gameplay/Interact", false)
                : null;

            manager.PushPause();
            isPlaying = true;
            cardIndex = 0;
            ShowCard();
        }

        private void Update()
        {
            if (!isPlaying)
                return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                Finish();
                return;
            }

            if (AdvancePressed())
                Advance();
        }

        private bool AdvancePressed()
        {
            if (interactAction != null && interactAction.WasPressedThisFrame())
                return true;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
                return true;

            Mouse mouse = Mouse.current;
            return mouse != null && mouse.leftButton.wasPressedThisFrame;
        }

        private void Advance()
        {
            cardIndex++;
            if (cardIndex >= cards.Length)
            {
                Finish();
                return;
            }

            ShowCard();
        }

        private void ShowCard()
        {
            narrationText.text = cards[cardIndex];
            advanceHint.text = cardIndex == cards.Length - 1
                ? "E / Enter / Click to begin   •   Esc to skip"
                : "E / Enter / Click to continue   •   Esc to skip";
            panel.SetActive(true);
        }

        private void Finish()
        {
            isPlaying = false;
            panel.SetActive(false);
            manager.PopPause();
        }
    }
}
