using UnityEngine;

namespace elemental.player
{
    public class PlayerManager : MonoBehaviour
    {
        public static PlayerManager Instance { get; private set; }

        [field: SerializeField] public PlayerMovementController PlayerMovementController { get; private set; }
        [field: SerializeField] public PlayerSpriteController PlayerSpriteController { get; private set; }
        public PlayerPowerBehaviourController PlayerPowerBehaviourController { get; private set; }

        private void Awake()
        {
            #region Singleton
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            #endregion
        }

        public void Initialize()
        {
            PlayerMovementController.Initialize();
            PlayerPowerBehaviourController = new PlayerPowerBehaviourController();
            PlayerSpriteController.Initialize();
        }
    }
}

