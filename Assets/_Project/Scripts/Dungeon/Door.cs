using DuckOrDie.Core;
using DuckOrDie.Player;
using DuckOrDie.UI;
using UnityEngine;

namespace DuckOrDie.Dungeon
{
    /// <summary>
    /// Puerta de una sala.
    /// - Cerrada: collider sólido.
    /// - Abierta: trigger que teletransporta a la puerta opuesta.
    /// - Con llave: permanece cerrada hasta que el jugador la desbloquea
    ///   (solo cuando la sala está limpia) gastando una llave.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Door : MonoBehaviour
    {
        [Header("Teletransporte")]
        [SerializeField, Min(0.2f)] private float spawnOffset = 2f;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite openSprite;
        [SerializeField] private Sprite closedSprite;
        [SerializeField] private Sprite lockedSprite;

        [Header("Llave")]
        [SerializeField] private bool requiresKey;
        [SerializeField] private FloatingText floatingTextPrefab;
        [SerializeField] private Transform floatingTextAnchor;

        private const float GlobalTeleportCooldown = 0.5f;
        private static float _globalCooldownUntil;

        private BoxCollider2D _collider;
        private DungeonGenerator _generator;
        private bool _wantsOpen = true;
        private bool _keyUnlocked;
        private bool _openState;
        private float _messageCooldown;

        public DoorDirection Direction { get; private set; }
        public Room Room { get; private set; }
        public Door TargetDoor { get; private set; }
        public bool RequiresKey => requiresKey;
        public bool IsKeyUnlocked => _keyUnlocked;
        public bool IsOpen => _openState;

        private void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        public void Initialize(DoorDirection direction, Room room, DungeonGenerator generator)
        {
            Direction = direction;
            Room = room;
            _generator = generator;
            _wantsOpen = true;
            RefreshState(true);
        }

        public void SetTarget(Door targetDoor)
        {
            TargetDoor = targetDoor;
        }

        /// <summary>Marca la puerta como cerrada con llave (tesoro).</summary>
        public void SetKeyLocked(bool locked)
        {
            requiresKey = locked;
            if (!locked)
                _keyUnlocked = true;

            RefreshState(false);
        }

        /// <summary>La sala pide abrir o cerrar la puerta. Las cerradas con llave no se abren.</summary>
        public void SetOpen(bool open)
        {
            _wantsOpen = open;
            RefreshState(false);
        }

        private void RefreshState(bool silent)
        {
            bool locked = requiresKey && !_keyUnlocked;
            bool open = !locked && _wantsOpen;

            if (_collider != null)
                _collider.isTrigger = open;

            _openState = open;

            Sprite sprite = locked
                ? (lockedSprite != null ? lockedSprite : closedSprite)
                : (open ? openSprite : closedSprite);

            if (spriteRenderer != null && sprite != null)
                spriteRenderer.sprite = sprite;

            if (!silent)
            {
                if (open && !_wasOpen)
                    PlaySfx(Sfx.DoorOpen, 0.55f, 1f);
                else if (!open && _wasOpen)
                    PlaySfx(Sfx.DoorClose, 0.55f, 1f);
            }

            _wasOpen = open;
        }

        private bool _wasOpen;

        private void Update()
        {
            if (_messageCooldown > 0f)
                _messageCooldown -= Time.deltaTime;
        }

        private void OnCollisionEnter2D(Collision2D collision) => TryUnlock(collision.collider);
        private void OnCollisionStay2D(Collision2D collision) => TryUnlock(collision.collider);

        private void TryUnlock(Collider2D other)
        {
            if (!requiresKey || _keyUnlocked || Time.timeScale <= 0f)
                return;

            if (Room != null && !Room.CanUnlockKeyDoors)
                return;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null || !player.IsAlive)
                return;

            if (!GameManager.HasInstance)
                return;

            if (GameManager.Instance.SpendKey())
            {
                UnlockKeyPair(true);
            }
            else if (_messageCooldown <= 0f)
            {
                _messageCooldown = 1.1f;
                ShowMessage("NECESITAS UNA LLAVE", new Color(1f, 0.55f, 0.45f));
                PlaySfx(Sfx.Unlock, 0.35f, 0.7f);
            }
        }

        private void UnlockKeyPair(bool playSound)
        {
            _keyUnlocked = true;
            requiresKey = false;

            if (playSound)
                PlaySfx(Sfx.Unlock, 0.8f, 1f);

            ShowMessage("¡ABIERTA!", new Color(1f, 0.85f, 0.4f));
            RefreshState(true);

            if (TargetDoor != null && !TargetDoor._keyUnlocked)
            {
                TargetDoor._keyUnlocked = true;
                TargetDoor.requiresKey = false;
                TargetDoor.RefreshState(true);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_openState || TargetDoor == null)
                return;

            if (Time.time < _globalCooldownUntil)
                return;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null || !player.IsAlive)
                return;

            _globalCooldownUntil = Time.time + GlobalTeleportCooldown;

            Vector2 targetDirection = TargetDoor.Direction.ToVector();
            Vector2 exitPosition = (Vector2)TargetDoor.transform.position - targetDirection * spawnOffset;

            player.TeleportTo(exitPosition);

            if (_generator != null && TargetDoor.Room != null)
                _generator.NotifyPlayerEnteredRoom(TargetDoor.Room);
        }

        private void ShowMessage(string message, Color color)
        {
            if (floatingTextPrefab == null)
                return;

            Vector3 position = floatingTextAnchor != null
                ? floatingTextAnchor.position
                : transform.position + Vector3.up * 1.2f;

            FloatingText text = Instantiate(floatingTextPrefab, position, Quaternion.identity);
            text.Show(message, color);
        }

        private static void PlaySfx(Sfx sound, float volume, float pitch)
        {
            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(sound, volume, pitch);
        }
    }
}
