using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

namespace elemental
{
    public class CharacterController : MonoBehaviour
    {
        [SerializeField] private bool canJump;
        [SerializeField] private bool canMove;
        [SerializeField] private bool canChangeState;
        [SerializeField] private float moveSpeed;
        [SerializeField] private float jumpForce;

        [SerializeField] private Rigidbody2D rb2D;
        [SerializeField] private Transform groundCheck;

        private float horizontal;

        public PowerStateController PowerStateController { get; private set; }

        private void Awake()
        {
            canJump = true;
            canMove = true;
            canChangeState = true;
            PowerStateController = new PowerStateController();
        }

        private void Start()
        {
            PowerStateController.Initialize();
        }

        private void FixedUpdate()
        {
            rb2D.linearVelocityX = horizontal;
        }

        public void Move(InputAction.CallbackContext context)
        {
            if (canMove)
            {
                Vector2 input = context.ReadValue<Vector2>();
                horizontal = input.x * moveSpeed;
            }
        }

        public void Jump(InputAction.CallbackContext context)
        {
            if (canJump
                && IsGrounded()
                && context.performed
                )
            {
                rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }

        public void Power(InputAction.CallbackContext context)
        {
            if (canChangeState && context.performed)
            {
                PowerStateController?.NextState();
            }
        }

        private bool IsGrounded()
        {
            var value = Physics2D.OverlapCapsule(groundCheck.position, new Vector2(0.5f, 0.1f), CapsuleDirection2D.Horizontal, 0f, LayerMask.GetMask("Ground"));
            return value;
        }
    }
}