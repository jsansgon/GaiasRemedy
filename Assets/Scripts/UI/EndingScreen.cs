using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GaiasRemedy
{
    public class EndingScreen : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Image background;
        [SerializeField] private Image slideImage;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text slideText;
        [SerializeField] private GameObject continueHint;
        [SerializeField] private GameObject buttonsRoot;
        [SerializeField] private Button primaryButton;
        [SerializeField] private TMP_Text primaryLabel;
        [SerializeField] private Button mainMenuButton;

        private EndingData ending;
        private int slideIndex;
        private int openedFrame;

        private void Awake()
        {
            panel.SetActive(false);
            primaryButton.onClick.AddListener(() => GameManager.Instance.StartNewGame());
            mainMenuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMainMenu());
        }

        private void OnEnable()
        {
            GameEvents.EndingTriggered += Show;
            GameEvents.SceneReady += OnSceneReady;
        }

        private void OnDisable()
        {
            GameEvents.EndingTriggered -= Show;
            GameEvents.SceneReady -= OnSceneReady;
        }

        private void OnSceneReady(bool _)
        {
            ending = null;
            panel.SetActive(false);
        }

        private void Show(EndingType type)
        {
            ending = GameManager.Instance.Endings.Get(type);
            if (ending == null)
            {
                Debug.LogError($"No EndingData assigned for {type}.");
                return;
            }

            openedFrame = Time.frameCount;
            background.color = ending.backgroundColor;
            titleText.text = ending.title;
            primaryLabel.text = ending.primaryButtonLabel;
            slideIndex = 0;
            panel.SetActive(true);
            ShowSlide();
        }

        private void ShowSlide()
        {
            bool hasSlides = ending.slides.Count > 0;
            EndingSlide slide = hasSlides ? ending.slides[slideIndex] : null;
            slideText.text = slide != null ? slide.text : "";
            slideImage.sprite = slide != null ? slide.image : null;
            slideImage.enabled = slideImage.sprite != null;

            bool last = !hasSlides || slideIndex >= ending.slides.Count - 1;
            continueHint.SetActive(!last);
            buttonsRoot.SetActive(last);
            if (last && EventSystem.current != null)
                MenuSelection.Select(primaryButton.gameObject);
        }

        private void Update()
        {
            if (ending == null || buttonsRoot.activeSelf || Time.frameCount == openedFrame)
                return;

            if (AdvancePressed())
            {
                slideIndex++;
                ShowSlide();
            }
        }

        private static bool AdvancePressed()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.eKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
                return true;

            Mouse mouse = Mouse.current;
            return mouse != null && mouse.leftButton.wasPressedThisFrame;
        }
    }
}
