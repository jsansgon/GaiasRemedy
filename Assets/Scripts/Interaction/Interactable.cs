using UnityEngine;

namespace GaiasRemedy
{
    public interface IInteractable
    {
        bool CanInteract { get; }
        Vector3 PromptPosition { get; }
        void Interact(PlayerInteractor interactor);
    }

    public abstract class Interactable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Vector2 promptOffset = new Vector2(0f, 1.2f);

        protected static GameManager Manager => GameManager.Instance;

        public virtual bool CanInteract => true;
        public Vector3 PromptPosition => transform.position + (Vector3)promptOffset;

        public abstract void Interact(PlayerInteractor interactor);

        protected static void Think(string text) => Manager.ShowThought(text);

        protected static void Say(DialogueData dialogue, string key, System.Action onComplete = null)
        {
            if (dialogue == null)
                return;

            DialogueRequest request = dialogue.CreateRequest(key);
            if (request == null)
            {
                Debug.LogWarning($"Dialogue '{dialogue.name}' has no lines for key '{key}'.");
                onComplete?.Invoke();
                return;
            }

            request.OnComplete = onComplete;
            GameEvents.RaiseDialogueRequested(request);
        }
    }
}
