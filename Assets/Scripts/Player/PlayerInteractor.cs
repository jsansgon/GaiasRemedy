using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GaiasRemedy
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private float radius = 0.9f;
        [SerializeField] private Vector2 probeOffset = new Vector2(0f, 0.4f);
        [SerializeField] private SpriteRenderer prompt;

        private AudioSource interactionAudio;
        private readonly List<Collider2D> hits = new List<Collider2D>();
        private ContactFilter2D filter;
        private InputAction interactAction;

        public IInteractable Current { get; private set; }

        private void Awake()
        {
            filter = ContactFilter2D.noFilter;
            interactionAudio = GetComponent<AudioSource>();
        }

        private void Start()
        {
            GameManager manager = GameManager.Instance;
            if (manager != null && manager.Input != null)
                interactAction = manager.Input.FindAction("Gameplay/Interact", true);
        }

        private void Update()
        {
            GameManager manager = GameManager.Instance;
            Current = manager == null || manager.InputLocked ? null : FindClosest();

            if (prompt != null)
            {
                prompt.enabled = Current != null;
                if (Current != null)
                    prompt.transform.position = Current.PromptPosition;
            }

            if (Current != null && interactAction != null && interactAction.WasPressedThisFrame() && !manager.UnlockedThisFrame)
            {
                Current.Interact(this);
                interactionAudio?.PlayOneShot(interactionAudio.clip);
            }
        }

        private IInteractable FindClosest()
        {
            Vector2 origin = (Vector2)transform.position + probeOffset;
            int count = Physics2D.OverlapCircle(origin, radius, filter, hits);

            IInteractable best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                IInteractable candidate = hits[i].GetComponentInParent<IInteractable>();
                if (candidate == null || !candidate.CanInteract || !((MonoBehaviour)candidate).isActiveAndEnabled)
                    continue;

                float distance = ((Vector2)hits[i].ClosestPoint(origin) - origin).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }
            return best;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position + (Vector3)probeOffset, radius);
        }
    }
}
