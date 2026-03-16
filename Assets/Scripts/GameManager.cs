using elemental.player;
using UnityEngine;

namespace elemental
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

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

        private void Start()
        {
            if (PlayerManager.Instance == null)
                return;
            PlayerManager.Instance.Initialize();
        }
    }
}

