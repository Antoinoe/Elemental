using System;
using UnityEngine;

namespace elemental
{
    [RequireComponent(typeof(SpriteRenderer)), RequireComponent(typeof(CharacterController))]
    public class PlayerVisualController : MonoBehaviour
    {
        [SerializeField] private Color defaultColor, fireColor, earthColor, airColor;
        private SpriteRenderer spriteRenderer;
        private CharacterController characterController;

        private readonly Color INVALID_STATE_COLOR = Color.white;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            
        }

        private void Start()
        {
            characterController.PowerStateController.OnPowerStateChanges += UpdateVisuals;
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