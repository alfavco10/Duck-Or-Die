using System;
using DuckOrDie.CameraSystem;
using DuckOrDie.Core;
using DuckOrDie.Dungeon;
using DuckOrDie.Enemies;
using UnityEngine;

namespace DuckOrDie.Player
{
    /// <summary>
    /// Objeto activo equipado por el jugador. Se usa con Q y se recarga al
    /// limpiar una sala. La UI escucha <see cref="Changed"/>.
    /// </summary>
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerActiveItem : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private PlayerInputHandler input;
        [SerializeField] private PlayerController controller;
        [SerializeField] private GameObject bombPrefab;

        [Header("Inicio (opcional)")]
        [SerializeField] private Items.ActiveItemData startingItem;

        private Items.ActiveItemData _data;
        private int _charges;

        public Items.ActiveItemData Data => _data;
        public bool HasItem => _data != null;
        public int Charges => _charges;
        public int MaxCharges => _data != null ? _data.maxCharges : 0;
        public bool IsReady => HasItem && _charges >= MaxCharges;

        /// <summary>(objeto, cargas actuales, cargas máximas)</summary>
        public event Action<Items.ActiveItemData, int, int> Changed;

        private void Awake()
        {
            if (input == null)
                input = GetComponent<PlayerInputHandler>();

            if (controller == null)
                controller = GetComponent<PlayerController>();

            if (startingItem != null)
                Equip(startingItem);
        }

        private void Start()
        {
            if (GameManager.HasInstance)
                GameManager.Instance.OnRoomCleared += HandleRoomCleared;
        }

        private void OnDestroy()
        {
            if (GameManager.HasInstance)
                GameManager.Instance.OnRoomCleared -= HandleRoomCleared;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f || _data == null)
                return;

            if (GameManager.HasInstance && (GameManager.Instance.IsDead || GameManager.Instance.RunWon))
                return;

            if (input.ItemPressed)
                TryUse();
        }

        public void Equip(Items.ActiveItemData item)
        {
            if (item == null)
                return;

            _data = item;
            _charges = item.maxCharges;
            Changed?.Invoke(_data, _charges, MaxCharges);
        }

        private void HandleRoomCleared(int totalRooms)
        {
            if (_data == null || _charges >= MaxCharges)
                return;

            _charges++;
            Changed?.Invoke(_data, _charges, MaxCharges);
        }

        private void TryUse()
        {
            if (!IsReady)
            {
                if (AudioManager.HasInstance)
                    AudioManager.Instance.PlaySfx(Sfx.MenuClick, 0.3f, 0.7f);
                return;
            }

            _charges = 0;
            Changed?.Invoke(_data, _charges, MaxCharges);

            switch (_data.effect)
            {
                case Items.ActiveItemEffect.Heal:
                    if (GameManager.HasInstance)
                        GameManager.Instance.Heal(_data.power);
                    PlaySfx(Sfx.Heal, 0.9f);
                    break;

                case Items.ActiveItemEffect.Nuke:
                    NukeRoom(_data.power);
                    PlaySfx(Sfx.Explosion, 1f);
                    break;

                case Items.ActiveItemEffect.Invincibility:
                    if (controller != null)
                        controller.GrantInvincibility(_data.power);
                    PlaySfx(Sfx.ActiveItem, 0.9f);
                    break;

                case Items.ActiveItemEffect.DamageUp:
                    if (PlayerStats.HasInstance)
                        PlayerStats.Instance.AddModifier(
                            new StatModifier(StatType.Damage, _data.power));
                    PlaySfx(Sfx.ActiveItem, 0.9f);
                    break;

                case Items.ActiveItemEffect.BombBag:
                    SpawnBombs(_data.power);
                    PlaySfx(Sfx.BombPlace, 0.9f);
                    break;
            }
        }

        private void NukeRoom(int damage)
        {
            DungeonGenerator generator = DungeonGenerator.Instance;
            if (generator == null || generator.CurrentRoom == null)
                return;

            EnemyHealth[] enemies =
                generator.CurrentRoom.GetComponentsInChildren<EnemyHealth>();

            foreach (EnemyHealth enemy in enemies)
            {
                if (enemy == null || !enemy.IsAlive)
                    continue;

                Vector2 direction = (Vector2)enemy.transform.position - (Vector2)transform.position;
                enemy.TakeDamage(new DamageInfo(damage, direction, 5f, gameObject));
            }

            CameraController.Shake(0.4f, 0.28f);
        }

        private void SpawnBombs(int count)
        {
            if (bombPrefab == null)
                return;

            for (int i = 0; i < count; i++)
            {
                float angle = i * Mathf.PI * 2f / Mathf.Max(1, count);
                Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 1.4f;
                Instantiate(bombPrefab, (Vector2)transform.position + offset, Quaternion.identity);
            }
        }

        private static void PlaySfx(Sfx sound, float volume)
        {
            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(sound, volume);
        }
    }
}
