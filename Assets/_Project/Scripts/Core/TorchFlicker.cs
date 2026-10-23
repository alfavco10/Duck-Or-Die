using UnityEngine;

namespace DuckOrDie.Core
{
    /// <summary>
    /// Parpadeo de antorcha: mueve la llama, respira el brillo y varía el
    /// tamaño con ruido para dar vida a las salas.
    /// </summary>
    public class TorchFlicker : MonoBehaviour
    {
        [SerializeField] private Transform flame;
        [SerializeField] private SpriteRenderer glow;
        [SerializeField, Min(0f)] private float flickerSpeed = 6f;
        [SerializeField, Min(0f)] private float flameWobble = 0.08f;
        [SerializeField, Min(0f)] private float glowMin = 0.18f;
        [SerializeField, Min(0f)] private float glowMax = 0.42f;

        private Vector3 _flameBasePosition;
        private Vector3 _flameBaseScale;
        private float _seed;
        private Color _glowBaseColor;

        private void Awake()
        {
            _seed = Random.Range(0f, 100f);

            if (flame != null)
            {
                _flameBasePosition = flame.localPosition;
                _flameBaseScale = flame.localScale;
            }

            if (glow != null)
                _glowBaseColor = glow.color;
        }

        private void Update()
        {
            float t = Time.time * flickerSpeed + _seed;
            float noise = Mathf.PerlinNoise(t, _seed) - 0.5f;

            if (flame != null)
            {
                flame.localPosition = _flameBasePosition + new Vector3(
                    noise * flameWobble,
                    Mathf.Abs(noise) * flameWobble * 0.8f,
                    0f);

                flame.localScale = new Vector3(
                    _flameBaseScale.x * (1f + noise * 0.25f),
                    _flameBaseScale.y * (1f - noise * 0.18f),
                    _flameBaseScale.z);
            }

            if (glow != null)
            {
                Color color = _glowBaseColor;
                color.a = Mathf.Lerp(glowMin, glowMax, Mathf.PerlinNoise(t * 0.8f, _seed + 17f));
                glow.color = color;
            }
        }
    }
}
