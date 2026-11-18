using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GaiasRemedy
{
    public class DialogueUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Image portrait;
        [SerializeField] private TMP_Text speakerText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private GameObject continueHint;
        [SerializeField] private Button[] choiceButtons;
        [SerializeField] private float charactersPerSecond = 40f;

        private readonly List<TMP_Text> choiceLabels = new List<TMP_Text>();
        private DialogueRequest current;
        private InputAction interactAction;
        private int lineIndex;
        private float visibleCharacters;
        private int openedFrame;
        private bool showingChoices;

        public bool IsOpen => current != null;

        private void Awake()
        {
            foreach (Button button in choiceButtons)
                choiceLabels.Add(button.GetComponentInChildren<TMP_Text>(true));

            for (int i = 0; i < choiceButtons.Length; i++)
            {
                int index = i;
                choiceButtons[i].onClick.AddListener(() => Choose(index));
            }
            panel.SetActive(false);
        }

        private void Start()
        {
            if (GameManager.Instance != null && GameManager.Instance.Input != null)
                interactAction = GameManager.Instance.Input.FindAction("Gameplay/Interact", true);
        }

        private void OnEnable()
        {
            GameEvents.DialogueRequested += Open;
            GameEvents.SceneReady += OnSceneReady;
        }

        private void OnDisable()
        {
            GameEvents.DialogueRequested -= Open;
            GameEvents.SceneReady -= OnSceneReady;
        }

        private void OnSceneReady(bool _)
        {
            if (IsOpen)
            {
                current = null;
                panel.SetActive(false);
            }
        }

        private void Open(DialogueRequest request)
        {
            if (IsOpen || request == null || request.Lines == null || request.Lines.Length == 0)
                return;

            current = request;
            lineIndex = 0;
            openedFrame = Time.frameCount;
            GameManager.Instance.PushPause();

            speakerText.text = request.Speaker;
            portrait.sprite = request.Portrait;
            portrait.enabled = request.Portrait != null;
            panel.SetActive(true);
            ShowLine();
        }

        private void ShowLine()
        {
            showingChoices = false;
            SetChoicesVisible(false);
            bodyText.text = current.Lines[lineIndex];
            bodyText.maxVisibleCharacters = 0;
            bodyText.ForceMeshUpdate();
            visibleCharacters = 0f;
            continueHint.SetActive(false);
        }

        private void Update()
        {
            if (!IsOpen)
                return;

            int total = bodyText.textInfo.characterCount;
            bool typing = bodyText.maxVisibleCharacters < total;
            if (typing)
            {
                visibleCharacters += charactersPerSecond * Time.unscaledDeltaTime;
                bodyText.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(visibleCharacters));
            }
            else if (!showingChoices)
            {
                bool lastLine = lineIndex == current.Lines.Length - 1;
                if (lastLine && HasChoices)
                    ShowChoices();
                else
                    continueHint.SetActive(true);
            }

            if (showingChoices || Time.frameCount == openedFrame || !AdvancePressed())
                return;

            if (typing)
            {
                bodyText.maxVisibleCharacters = total;
                visibleCharacters = total;
                return;
            }

            if (lineIndex < current.Lines.Length - 1)
            {
                lineIndex++;
                ShowLine();
            }
            else if (!HasChoices)
            {
                Close(-1);
            }
        }

        private bool HasChoices => current.Choices != null && current.Choices.Length > 0;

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

        private void ShowChoices()
        {
            showingChoices = true;
            continueHint.SetActive(false);
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                bool used = i < current.Choices.Length;
                choiceButtons[i].gameObject.SetActive(used);
                if (used && choiceLabels[i] != null)
                    choiceLabels[i].text = current.Choices[i];
            }

            if (EventSystem.current != null && choiceButtons.Length > 0)
                MenuSelection.Select(choiceButtons[0].gameObject);
        }

        private void SetChoicesVisible(bool visible)
        {
            foreach (Button button in choiceButtons)
                button.gameObject.SetActive(visible);
        }

        private void Choose(int index)
        {
            if (showingChoices)
                Close(index);
        }

        private void Close(int choice)
        {
            DialogueRequest finished = current;
            current = null;
            showingChoices = false;
            panel.SetActive(false);
            if (EventSystem.current != null)
                MenuSelection.Clear();

            GameManager.Instance.PopPause();

            if (choice >= 0)
                finished.OnChoice?.Invoke(choice);
            finished.OnComplete?.Invoke();
        }
    }
}
