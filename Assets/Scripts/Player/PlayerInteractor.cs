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
        private float viewAngle = 100f;
        private float alignmentWeight = 0.25f;
        private PlayerMovement movement;

        public IInteractable Current { get; private set; }

        private void Awake()
        {
            filter = ContactFilter2D.noFilter;
            interactionAudio = GetComponent<AudioSource>();
            movement = GetComponent<PlayerMovement>();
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
            Vector2 facing = movement != null ? movement.Facing : Vector2.down;
            float minAlignment = Mathf.Cos(viewAngle * 0.5f * Mathf.Deg2Rad);
            int count = Physics2D.OverlapCircle(origin, radius, filter, hits);

            IInteractable best = null;
            float bestScore = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                IInteractable candidate = hits[i].GetComponentInParent<IInteractable>();
                if (candidate == null || !candidate.CanInteract || !((MonoBehaviour)candidate).isActiveAndEnabled)
                    continue;

                Vector2 toTarget = candidate.InteractionPoint(origin) - origin;
                float distance = toTarget.magnitude;
                float alignment = distance < 0.01f ? 1f : Vector2.Dot(toTarget / distance, facing);
                if (alignment < minAlignment)
                    continue;

                float score = distance - alignment * alignmentWeight;
                if (score < bestScore)
                {
                    bestScore = score;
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
