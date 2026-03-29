using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace elemental.player
{
    [RequireComponent(typeof(SpriteRenderer)), RequireComponent(typeof(PlayerMovementController))]
    public class PlayerSpriteController : MonoBehaviour
    {
        [SerializeField] private Color defaultColor, fireColor, earthColor, airColor;
        private SpriteRenderer spriteRenderer;
        private PlayerPowerBehaviourController powerBehaviourController;
        private PlayerMovementController playerMovementController;

        private readonly Color INVALID_STATE_COLOR = Color.white;

        private float spriteScale = 0.5f;

        internal void Initialize()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();

            powerBehaviourController = PlayerManager.Instance.PlayerPowerBehaviourController;
            powerBehaviourController.OnPowerStateChanges += UpdateVisuals;

            playerMovementController = PlayerManager.Instance.PlayerMovementController;
            playerMovementController.OnHorizontalDirectionChanges += UpdateSpriteDirection;

            //delete when game events are setup
            Debug.LogWarning("PlayerSpriteController is triggering the event manually. This should be removed when game events are setup.");
            powerBehaviourController.TriggerEvent();
        }

        private void UpdateSpriteDirection(EDirection direction)
        {
            //spriteRenderer.flipX = direction == EDirection.Left;
            

            //TODO: delete this when sprite is implemented
            var xScale = direction == EDirection.Left ? -spriteScale : spriteScale;
            transform.localScale = new Vector3(xScale, transform.localScale.y, transform.localScale.z);
        }

        private void UpdateVisuals(EPowerState state)
        {
            spriteRenderer.color = state switch
            {
                EPowerState.Default => defaultColor,
                EPowerState.Fire    => fireColor,
                EPowerState.Earth   => earthColor,
                EPowerState.Wind    => airColor,
                _                   => INVALID_STATE_COLOR
            };
        }

        internal void Finish()
        {
            powerBehaviourController.OnPowerStateChanges -= UpdateVisuals;
            playerMovementController.OnHorizontalDirectionChanges -= UpdateSpriteDirection;
        }
    }
}