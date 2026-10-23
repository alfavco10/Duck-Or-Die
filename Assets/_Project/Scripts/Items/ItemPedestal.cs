using System.Collections;
using DuckOrDie.Player;
using DuckOrDie.UI;
using UnityEngine;

namespace DuckOrDie.Items
{
    /// <summary>
    /// Pedestal de la sala de tesoro. Puede contener un objeto pasivo o uno
    /// activo. Flota, brilla y se recoge al tocarlo.
    /// </summary>
    public class ItemPedestal : MonoBehaviour
    {
        [Header("Objeto")]
        [SerializeField] private PassiveItemData passiveItem;
        [SerializeField] private ActiveItemData activeItem;
        [SerializeField] private SpriteRenderer itemRenderer;
        [SerializeField] private Transform itemVisual;

        [Header("Animación")]
        [SerializeField, Min(0f)] private float bobHeight = 0.12f;
        [SerializeField, Min(0f)] private float bobSpeed = 2f;
        [SerializeField, Min(1f)] private float pickupPopScale = 1.4f;
        [SerializeField, Min(0.05f)] private float pickupDuration = 0.25f;

        [Header("Feedback")]
        [SerializeField] private FloatingText floatingTextPrefab;
        [SerializeField] private Transform floatingTextAnchor;
        [SerializeField] private SpriteRenderer glowRenderer;
        [SerializeField] private Color glowColor = new Color(1f, 0.8f, 0.25f);

        private bool _collected;
        private Vector3 _visualBasePosition;
        private float _phase;

        public PassiveItemData PassiveItem => passiveItem;
        public ActiveItemData ActiveItem => activeItem;
        public bool HasItem => passiveItem != null || activeItem != null;

        private void Awake()
        {
            if (itemVisual != null)
                _visualBasePosition = itemVisual.localPosition;

            _phase = Random.Range(0f, Mathf.PI * 2f);
            RefreshVisual();
        }

        private void Update()
        {
            if (itemVisual != null && !_collected)
            {
                float bob = Mathf.Sin(Time.time * bobSpeed + _phase) * bobHeight;
                itemVisual.localPosition = _visualBasePosition + Vector3.up * bob;
                itemVisual.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * bobSpeed * 0.7f + _phase) * 4f);
            }

            if (glowRenderer != null && !_collected)
            {
                Color color = glowColor;
                color.a = 0.25f + Mathf.Sin(Time.time * 2.4f + _phase) * 0.1f;
                glowRenderer.color = color;
            }
        }

        public void SetItem(PassiveItemData passive, ActiveItemData active)
        {
            passiveItem = passive;
            activeItem = active;
            _collected = false;
            RefreshVisual();
        }

        public void SetPassive(PassiveItemData item) => SetItem(item, null);
        public void SetActive(ActiveItemData item) => SetItem(null, item);

        private void RefreshVisual()
        {
            Sprite icon = passiveItem != null ? passiveItem.icon : activeItem != null ? activeItem.icon : null;

            if (itemRenderer != null)
            {
                itemRenderer.sprite = icon;
                itemRenderer.enabled = icon != null;
            }

            if (glowRenderer != null)
                glowRenderer.enabled = HasItem;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryCollect(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryCollect(other);
        }

        private void TryCollect(Collider2D other)
        {
            if (_collected || !HasItem || Time.timeScale <= 0f)
                return;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null || !player.IsAlive)
                return;

            _collected = true;

            string message;
            Color color;

            if (activeItem != null)
            {
                ItemUse.ApplyActive(activeItem);
                message = activeItem.pickupMessage;
                color = activeItem.pickupTextColor;
            }
            else
            {
                ItemUse.ApplyPassive(passiveItem);
                message = passiveItem.pickupMessage;
                color = passiveItem.pickupTextColor;
            }

            ShowMessage(message, color);
            StartCoroutine(PickupRoutine());

            Collider2D[] colliders = GetComponents<Collider2D>();
            foreach (Collider2D col in colliders)
                col.enabled = false;
        }

        private void ShowMessage(string message, Color color)
        {
            if (floatingTextPrefab == null)
                return;

            Vector3 position = floatingTextAnchor != null
                ? floatingTextAnchor.position
                : transform.position + Vector3.up * 1.4f;

            FloatingText text = Instantiate(floatingTextPrefab, position, Quaternion.identity);
            text.Show(message, color);
        }

        private IEnumerator PickupRoutine()
        {
            if (itemVisual == null)
                yield break;

            Vector3 start = itemVisual.localScale;
            Vector3 end = start * pickupPopScale;
            float elapsed = 0f;

            while (elapsed < pickupDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / pickupDuration);
                itemVisual.localScale = Vector3.Lerp(start, end, t);
                itemVisual.localPosition = _visualBasePosition + Vector3.up * (t * 0.7f);

                if (itemRenderer != null)
                {
                    Color color = itemRenderer.color;
                    color.a = 1f - t;
                    itemRenderer.color = color;
                }

                yield return null;
            }

            if (itemRenderer != null)
                itemRenderer.enabled = false;

            if (glowRenderer != null)
                glowRenderer.enabled = false;
        }
    }
}
