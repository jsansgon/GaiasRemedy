using UnityEngine;
using UnityEngine.InputSystem;

namespace GaiasRemedy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        private static readonly int LookX = Animator.StringToHash("LookX");
        private static readonly int LookY = Animator.StringToHash("LookY");
        private static readonly int Speed = Animator.StringToHash("Speed");

        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private Animator animator;

        private Rigidbody2D body;
        private InputAction moveAction;
        private Vector2 input;

        public Vector2 Facing { get; private set; } = Vector2.down;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (animator == null)
                animator = GetComponentInChildren<Animator>();
        }

        private void Start()
        {
            GameManager manager = GameManager.Instance;
            if (manager != null && manager.Input != null)
                moveAction = manager.Input.FindAction("Gameplay/Move", true);
            Face(Facing);
        }

        private void Update()
        {
            GameManager manager = GameManager.Instance;
            bool locked = manager == null || manager.InputLocked;
            input = locked || moveAction == null ? Vector2.zero : moveAction.ReadValue<Vector2>();

            if (input.sqrMagnitude > 1f)
                input.Normalize();

            if (input.sqrMagnitude > 0.01f)
                Facing = input;

            if (animator != null)
            {
                animator.SetFloat(LookX, Facing.x);
                animator.SetFloat(LookY, Facing.y);
                animator.SetFloat(Speed, input.magnitude);
            }
        }

        private void FixedUpdate()
        {
            body.linearVelocity = input * moveSpeed;
        }

        public void Face(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.01f)
                return;

            Facing = direction.normalized;
            if (animator != null)
            {
                animator.SetFloat(LookX, Facing.x);
                animator.SetFloat(LookY, Facing.y);
                animator.SetFloat(Speed, 0f);
            }
        }
    }
}
