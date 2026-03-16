using UnityEngine;

namespace elemental
{
    public class PlayerManager : MonoBehaviour
    {
        public static PlayerManager Instance { get; private set; }

        [field : SerializeField] public CharacterController CharacterController { get; private set; }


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
    }
}

