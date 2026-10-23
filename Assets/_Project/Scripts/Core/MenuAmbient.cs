using UnityEngine;

namespace DuckOrDie.Core
{
    /// <summary>
    /// Brasas/destellos flotantes para el menú principal. Sin partículas de
    /// Unity: sprites reciclados, baratos y fáciles de generar por código.
    /// </summary>
    public class MenuAmbient : MonoBehaviour
    {
        [SerializeField] private Sprite emberSprite;
        [SerializeField, Min(1)] private int count = 22;
        [SerializeField] private Vector2 area = new Vector2(16f, 8f);
        [SerializeField, Min(0.01f)] private float minSpeed = 0.25f;
        [SerializeField, Min(0.01f)] private float maxSpeed = 0.9f;
        [SerializeField] private Color[] colors =
        {
            new Color(1f, 0.55f, 0.15f, 0.8f),
            new Color(1f, 0.8f, 0.3f, 0.7f),
            new Color(0.55f, 0.8f, 1f, 0.6f)
        };

        private class Ember
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public float Speed;
            public float Phase;
            public float Drift;
            public float BaseAlpha;
            public Vector3 BaseScale;
        }

        private Ember[] _embers;

        private void Start()
        {
            if (emberSprite == null)
                return;

            _embers = new Ember[count];

            for (int i = 0; i < count; i++)
            {
                GameObject go = new GameObject($"Ember_{i}");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = new Vector3(
                    Random.Range(-area.x * 0.5f, area.x * 0.5f),
                    Random.Range(-area.y * 0.5f, area.y * 0.5f),
                    0f);

                SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = emberSprite;
                renderer.color = colors.Length > 0 ? colors[Random.Range(0, colors.Length)] : Color.white;
                renderer.sortingOrder = 5;

                float scale = Random.Range(0.08f, 0.22f);
                go.transform.localScale = Vector3.one * scale;

                _embers[i] = new Ember
                {
                    Transform = go.transform,
                    Renderer = renderer,
                    Speed = Random.Range(minSpeed, maxSpeed),
                    Phase = Random.Range(0f, Mathf.PI * 2f),
                    Drift = Random.Range(0.15f, 0.5f),
                    BaseAlpha = renderer.color.a,
                    BaseScale = go.transform.localScale
                };
            }
        }

        private void Update()
        {
            if (_embers == null)
                return;

            for (int i = 0; i < _embers.Length; i++)
            {
                Ember ember = _embers[i];
                if (ember.Transform == null)
                    continue;

                Vector3 position = ember.Transform.localPosition;
                position.y += ember.Speed * Time.deltaTime;
                position.x += Mathf.Sin(Time.time * 0.8f + ember.Phase) * ember.Drift * Time.deltaTime;

                if (position.y > area.y * 0.5f)
                {
                    position.y = -area.y * 0.5f;
                    position.x = Random.Range(-area.x * 0.5f, area.x * 0.5f);
                }

                ember.Transform.localPosition = position;

                float flicker = 0.65f + Mathf.Sin(Time.time * 3f + ember.Phase) * 0.35f;
                Color color = ember.Renderer.color;
                color.a = ember.BaseAlpha * flicker;
                ember.Renderer.color = color;
                ember.Transform.localScale = ember.BaseScale * (0.9f + flicker * 0.2f);
            }
        }
    }
}
