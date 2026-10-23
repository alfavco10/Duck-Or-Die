using DuckOrDie.Core;
using UnityEngine;

namespace DuckOrDie.Player
{
    /// <summary>
    /// Coloca una bomba si el jugador tiene al menos una.
    /// La lógica de explosión vive en Bomb.cs.
    /// </summary>
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerBombController : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private PlayerInputHandler input;
        [SerializeField] private GameObject bombPrefab;
        [SerializeField] private Transform dropPoint;

        [Header("Ajustes")]
        [SerializeField] private Vector2 dropOffset = new Vector2(0f, -0.35f);

        private void Awake()
        {
            if (input == null)
                input = GetComponent<PlayerInputHandler>();
        }

        private void Update()
        {
            if (GameManager.HasInstance && GameManager.Instance.IsDead)
                return;

            if (input.BombPressed)
                TryPlaceBomb();
        }

        public bool TryPlaceBomb()
        {
            if (bombPrefab == null || !GameManager.HasInstance)
                return false;

            if (!GameManager.Instance.SpendBomb())
                return false;

            Vector2 position = dropPoint != null
                ? dropPoint.position
                : (Vector2)transform.position + dropOffset;

            Instantiate(bombPrefab, position, Quaternion.identity);
            return true;
        }
    }
}
