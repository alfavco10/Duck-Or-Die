using DuckOrDie.Core;
using DuckOrDie.Player;
using TMPro;
using UnityEngine;

namespace DuckOrDie.Dungeon
{
    /// <summary>
    /// Trampilla que aparece en la sala del jefe al morir este. Al pisarla
    /// avanza al siguiente piso (o termina la partida en el último piso).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class FloorHatch : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private SpriteRenderer hatchRenderer;
        [SerializeField] private SpriteRenderer glowRenderer;
        [SerializeField] private SpriteRenderer beamRenderer;
        [SerializeField] private TMP_Text promptLabel;

        [Header("Animación")]
        [SerializeField, Min(0f)] private float pulseSpeed = 2.2f;
        [SerializeField, Min(0f)] private float glowPulse = 0.22f;
        [SerializeField, Min(0f)] private float bobHeight = 0.06f;

        private DungeonGenerator _generator;
        private bool _finalFloor;
        private bool _used;
        private float _spawnTime;
        private Vector3 _basePosition;
        private Color _glowColor = Color.white;

        public bool IsFinalFloor => _finalFloor;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;

            if (hatchRenderer == null)
                hatchRenderer = GetComponentInChildren<SpriteRenderer>();

            if (glowRenderer != null)
                _glowColor = glowRenderer.color;

            _basePosition = transform.localPosition;
            _spawnTime = Time.time;
        }

        public void Setup(DungeonGenerator generator, bool finalFloor)
        {
            _generator = generator;
            _finalFloor = finalFloor;

            if (promptLabel != null)
            {
                promptLabel.text = finalFloor ? "ESCAPAR" : "SIGUIENTE PISO";
                promptLabel.color = finalFloor
                    ? new Color(1f, 0.9f, 0.55f)
                    : new Color(0.75f, 1f, 0.85f);
            }

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.HatchOpen, 0.9f);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f)
                return;

            float t = Time.time - _spawnTime;
            float pulse = 1f + Mathf.Sin(t * pulseSpeed) * 0.05f;

            if (hatchRenderer != null)
            {
                Color color = hatchRenderer.color;
                color.a = Mathf.Clamp01(t * 2f);
                hatchRenderer.color = color;
                hatchRenderer.transform.localScale = Vector3.one * pulse;
            }

            if (glowRenderer != null)
            {
                Color color = _glowColor;
                color.a = (0.35f + Mathf.Sin(t * pulseSpeed * 1.4f) * glowPulse) * Mathf.Clamp01(t * 1.8f);
                glowRenderer.color = color;
                glowRenderer.transform.localScale = Vector3.one * (1f + Mathf.Sin(t * pulseSpeed) * 0.08f);
            }

            if (beamRenderer != null)
            {
                Color color = beamRenderer.color;
                color.a = 0.18f + Mathf.Sin(t * 2.6f) * 0.06f;
                beamRenderer.color = color;
            }

            transform.localPosition = _basePosition + Vector3.up * (Mathf.Sin(t * 2f) * bobHeight);

            if (promptLabel != null)
            {
                Color color = promptLabel.color;
                color.a = Mathf.Clamp01((t - 0.3f) * 2f) * (0.75f + Mathf.Sin(t * 3f) * 0.25f);
                promptLabel.color = color;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryUse(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryUse(other);
        }

        private void TryUse(Collider2D other)
        {
            if (_used || Time.timeScale <= 0f || _generator == null)
                return;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null || !player.IsAlive)
                return;

            _used = true;

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.FloorTransition, 1f);

            _generator.RequestAdvanceFloor(_finalFloor);
        }
    }
}
