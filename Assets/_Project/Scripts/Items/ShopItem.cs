using DuckOrDie.Core;
using DuckOrDie.Player;
using DuckOrDie.UI;
using TMPro;
using UnityEngine;

namespace DuckOrDie.Items
{
    /// <summary>
    /// Objeto en venta dentro de la tienda. Se compra al tocarlo si hay
    /// monedas suficientes.
    /// </summary>
    public class ShopItem : MonoBehaviour
    {
        [Header("Contenido")]
        [SerializeField] private PassiveItemData passiveItem;
        [SerializeField] private ActiveItemData activeItem;
        [SerializeField, Min(0)] private int price = 15;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer itemRenderer;
        [SerializeField] private Transform itemVisual;
        [SerializeField] private SpriteRenderer glowRenderer;
        [SerializeField] private TMP_Text priceLabel;

        [Header("Feedback")]
        [SerializeField] private FloatingText floatingTextPrefab;
        [SerializeField] private Transform floatingTextAnchor;

        private bool _sold;
        private float _messageCooldown;
        private Vector3 _baseVisualPosition;

        public PassiveItemData PassiveItem => passiveItem;
        public ActiveItemData ActiveItem => activeItem;
        public int Price => price;
        public bool Sold => _sold;

        private void Awake()
        {
            if (itemVisual != null)
                _baseVisualPosition = itemVisual.localPosition;

            Refresh();
        }

        public void SetItem(PassiveItemData passive, ActiveItemData active, int itemPrice)
        {
            passiveItem = passive;
            activeItem = active;
            price = Mathf.Max(0, itemPrice);
            _sold = false;
            Refresh();
        }

        private void Update()
        {
            if (_messageCooldown > 0f)
                _messageCooldown -= Time.deltaTime;

            if (itemVisual != null && !_sold)
            {
                float bob = Mathf.Sin(Time.time * 2.2f + GetHashCode()) * 0.07f;
                itemVisual.localPosition = _baseVisualPosition + Vector3.up * bob;
            }

            if (glowRenderer != null && !_sold)
            {
                Color color = new Color(0.45f, 1f, 0.55f, 0.28f + Mathf.Sin(Time.time * 2f) * 0.08f);
                glowRenderer.color = color;
            }
        }

        private void Refresh()
        {
            Sprite icon = passiveItem != null ? passiveItem.icon : activeItem != null ? activeItem.icon : null;

            if (itemRenderer != null)
            {
                itemRenderer.sprite = icon;
                itemRenderer.enabled = icon != null && !_sold;
            }

            if (priceLabel != null)
            {
                priceLabel.text = _sold ? "VENDIDO" : $"{price} $";
                priceLabel.color = _sold
                    ? new Color(0.6f, 0.6f, 0.6f)
                    : new Color(1f, 0.85f, 0.35f);
            }

            if (glowRenderer != null)
                glowRenderer.enabled = icon != null && !_sold;
        }

        private void OnTriggerEnter2D(Collider2D other) => TryBuy(other);
        private void OnTriggerStay2D(Collider2D other) => TryBuy(other);

        private void TryBuy(Collider2D other)
        {
            if (_sold || Time.timeScale <= 0f)
                return;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null || !player.IsAlive)
                return;

            if (!GameManager.HasInstance || !GameManager.Instance.SpendCoins(price))
            {
                if (_messageCooldown <= 0f)
                {
                    _messageCooldown = 1.2f;
                    int missing = GameManager.HasInstance ? Mathf.Max(0, price - GameManager.Instance.Coins) : price;
                    ShowMessage($"FALTAN {missing} MONEDAS", new Color(1f, 0.5f, 0.45f));
                }
                return;
            }

            if (passiveItem != null)
                ItemUse.ApplyPassive(passiveItem);
            else if (activeItem != null)
                ItemUse.ApplyActive(activeItem);

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.ShopBuy, 0.9f);

            _sold = true;
            ShowMessage("¡COMPRADO!", new Color(1f, 0.9f, 0.4f));
            Refresh();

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
                : transform.position + Vector3.up * 1.2f;

            FloatingText text = Instantiate(floatingTextPrefab, position, Quaternion.identity);
            text.Show(message, color);
        }
    }
}
