using UnityEngine;

namespace GaiasRemedy
{
    public interface IInteractable
    {
        bool CanInteract { get; }
        Vector3 PromptPosition { get; }
        Vector2 InteractionPoint(Vector2 from);
        void Interact(PlayerInteractor interactor);
    }

    public abstract class Interactable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Vector2 promptOffset = new Vector2(0f, 1.2f);

        private Collider2D facingCollider;

        private bool facingColliderSearched;

        protected static GameManager Manager => GameManager.Instance;

        public virtual bool CanInteract => true;
        public Vector3 PromptPosition => transform.position + (Vector3)promptOffset;

        public Vector2 InteractionPoint(Vector2 from)
        {
            if (facingCollider == null && !facingColliderSearched)
            {
                facingColliderSearched = true;
                foreach (Collider2D col in GetComponentsInChildren<Collider2D>(true))
                {
                    if (!col.isTrigger)
                    {
                        facingCollider = col;
                        break;
                    }
                }
            }

            if (facingCollider != null && facingCollider.enabled && facingCollider.gameObject.activeInHierarchy)
                return facingCollider.ClosestPoint(from);

            return transform.position;
        }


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
