using System;
using UnityEngine;

namespace elemental.player
{
    [RequireComponent(typeof(SpriteRenderer)), RequireComponent(typeof(PlayerMovementController))]
    public class PlayerSpriteController : MonoBehaviour
    {
        [SerializeField] private Color defaultColor, fireColor, earthColor, airColor;
        private SpriteRenderer spriteRenderer;
        private PlayerPowerBehaviourController powerBehaviourController;

        private readonly Color INVALID_STATE_COLOR = Color.white;

        internal void Initialize()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            powerBehaviourController = PlayerManager.Instance.PlayerPowerBehaviourController;
            powerBehaviourController.OnPowerStateChanges += UpdateVisuals;

            //delete when game events are setup
            Debug.LogWarning("PlayerSpriteController is triggering the event manually. This should be removed when game events are setup.");
            powerBehaviourController.TriggerEvent();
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

    }
}