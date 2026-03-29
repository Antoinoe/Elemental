using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace elemental.player
{

    public class PlayerMovementController : MonoBehaviour
    {
        [SerializeField] private bool canJump;
        [SerializeField] private bool canMove;
        [SerializeField] private bool canChangeState;
        [SerializeField] private float moveSpeed;
        [SerializeField] private float jumpForce;

        [SerializeField] private Rigidbody2D rb2D;
        [SerializeField] private Transform groundCheck;

        internal event Action<EDirection> OnHorizontalDirectionChanges;

        private float horizontal;
        private EDirection currentDirection;

        private void Start()
        {
            //TODO : Set this elsewhere so everything triggers correctly
            currentDirection = EDirection.Right;
            OnHorizontalDirectionChanges?.Invoke(currentDirection);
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

                //handle direction change
                if(horizontal > 0 && currentDirection == EDirection.Left)
                {
                    currentDirection = EDirection.Right;
                    OnHorizontalDirectionChanges?.Invoke(currentDirection);
                }
                else if(horizontal < 0 && currentDirection == EDirection.Right)
                {
                    currentDirection = EDirection.Left;
                    OnHorizontalDirectionChanges?.Invoke(currentDirection);
                }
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
                PlayerManager.Instance.PlayerPowerBehaviourController.NextState();
            }
        }

        private bool IsGrounded()
        {
            var value = Physics2D.OverlapCapsule(groundCheck.position, new Vector2(0.5f, 0.1f), CapsuleDirection2D.Horizontal, 0f, LayerMask.GetMask("Ground"));
            return value;
        }

        internal void Initialize()
        {
            canJump = true;
            canMove = true;
            canChangeState = true;
        }
    }
}