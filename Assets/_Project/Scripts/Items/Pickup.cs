using DuckOrDie.Core;
using DuckOrDie.Player;
using UnityEngine;

namespace DuckOrDie.Items
{
    public enum PickupType
    {
        HalfHeart,
        FullHeart,
        Coin,
        Bomb,
        Key
    }

    /// <summary>
    /// Consumible del suelo: corazón, moneda, bomba o llave.
    /// Se acerca al jugador dentro de un radio de imán.
    /// </summary>
    public class Pickup : MonoBehaviour
    {
        [Header("Contenido")]
        [SerializeField] private PickupType type = PickupType.Coin;
        [SerializeField, Min(1)] private int amount = 1;

        [Header("Comportamiento")]
        [SerializeField, Min(0f)] private float magnetRadius = 1.8f;
        [SerializeField, Min(0f)] private float magnetSpeed = 7f;
        [Tooltip("0 = no se destruye por tiempo.")]
        [SerializeField, Min(0f)] private float lifetime = 0f;

        private Transform _player;

        private void Start()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player != null)
                _player = player.transform;

            if (lifetime > 0f)
                Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            if (_player == null)
                return;

            Vector2 toPlayer = (Vector2)_player.position - (Vector2)transform.position;
            if (toPlayer.sqrMagnitude <= magnetRadius * magnetRadius)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    _player.position,
                    magnetSpeed * Time.deltaTime);
            }
        }

        private void OnTriggerEnter2D(Collider2D other) => TryCollect(other);
        private void OnTriggerStay2D(Collider2D other) => TryCollect(other);

        private void TryCollect(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController>() == null)
                return;

            Collect();
        }

        private void Collect()
        {
            if (!GameManager.HasInstance)
                return;

            GameManager manager = GameManager.Instance;

            // Los corazones permanecen en el suelo si el jugador está al máximo.
            // Al recibir daño, OnTriggerStay2D vuelve a intentar la recogida.
            if (type == PickupType.HalfHeart || type == PickupType.FullHeart)
            {
                if (manager.CurrentHealth >= manager.MaxHealth)
                    return;
            }

            switch (type)
            {
                case PickupType.HalfHeart:
                    manager.Heal(1);
                    break;
                case PickupType.FullHeart:
                    manager.Heal(2);
                    break;
                case PickupType.Coin:
                    manager.AddCoins(amount);
                    break;
                case PickupType.Bomb:
                    manager.AddBombs(amount);
                    break;
                case PickupType.Key:
                    manager.AddKeys(amount);
                    break;
            }

            if (AudioManager.HasInstance)
            {
                Sfx sound = type == PickupType.Coin ? Sfx.Coin
                    : type == PickupType.Key ? Sfx.Key
                    : type == PickupType.Bomb ? Sfx.BombPickup
                    : Sfx.Heart;
                AudioManager.Instance.PlaySfx(sound, 0.75f, Random.Range(0.96f, 1.05f));
            }

            Destroy(gameObject);
        }
    }
}
