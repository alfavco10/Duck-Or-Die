using DuckOrDie.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Micro-animación y sonido para botones. Escala al pasar el ratón o
    /// seleccionar con teclado/mando, y suena al pulsar.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class ButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        ISelectHandler, IDeselectHandler
    {
        [SerializeField, Min(1f)] private float hoverScale = 1.045f;
        [SerializeField, Min(1f)] private float selectedScale = 1.025f;
        [SerializeField, Min(0.01f)] private float lerpSpeed = 12f;

        private Button _button;
        private bool _hovered;
        private bool _selected;
        private Vector3 _baseScale;
        private float _target = 1f;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _baseScale = transform.localScale;
            _button.onClick.AddListener(PlayClick);
        }

        private void OnDestroy()
        {
            if (_button != null)
                _button.onClick.RemoveListener(PlayClick);
        }

        private void Update()
        {
            _target = _hovered ? hoverScale : (_selected ? selectedScale : 1f);
            float current = transform.localScale.x / Mathf.Max(0.0001f, _baseScale.x);
            float next = Mathf.Lerp(current, _target, 1f - Mathf.Exp(-lerpSpeed * Time.unscaledDeltaTime));
            transform.localScale = _baseScale * next;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.MenuHover, 0.25f, 1.15f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
        }

        public void OnSelect(BaseEventData eventData)
        {
            _selected = true;
        }

        public void OnDeselect(BaseEventData eventData)
        {
            _selected = false;
        }

        private void PlayClick()
        {
            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.MenuClick, 0.6f);
        }
    }
}
