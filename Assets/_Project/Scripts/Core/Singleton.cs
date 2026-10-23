using UnityEngine;

namespace DuckOrDie.Core
{
    /// <summary>
    /// Singleton genérico y perezoso para managers de escena.
    /// Si aparece un duplicado, se destruye el nuevo objeto.
    /// </summary>
    public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        public static T Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [Header("Singleton")]
        [Tooltip("Mantener el objeto entre cambios de escena.")]
        [SerializeField] private bool persistAcrossScenes = false;

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = (T)(object)this;

            if (persistAcrossScenes && transform.parent == null)
                DontDestroyOnLoad(gameObject);
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}
