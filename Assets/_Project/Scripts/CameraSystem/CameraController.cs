using DuckOrDie.Dungeon;
using UnityEngine;

namespace DuckOrDie.CameraSystem
{
    /// <summary>
    /// Cámara fija por sala con transición suave entre habitaciones y
    /// sacudida (screen shake) para impactos, bombas y bosses.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        public static CameraController Instance { get; private set; }

        [Header("Seguimiento")]
        [SerializeField] private Transform target;
        [SerializeField] private bool followPlayerWithinRoom = false;
        [SerializeField] private Vector2 followOffset;

        [Header("Transición")]
        [SerializeField, Min(0.01f)] private float smoothTime = 0.25f;

        private Camera _camera;
        private Room _currentRoom;
        private Vector3 _smoothedPosition;
        private Vector3 _velocity;

        private float _shakeTime;
        private float _shakeDuration;
        private float _shakeMagnitude;

        public Room CurrentRoom => _currentRoom;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            Instance = this;
            _smoothedPosition = transform.position;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void LateUpdate()
        {
            Vector3 desired = GetDesiredPosition();
            _smoothedPosition = Vector3.SmoothDamp(
                _smoothedPosition, desired, ref _velocity, smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);

            Vector3 offset = Vector3.zero;
            if (_shakeTime > 0f)
            {
                _shakeTime -= Time.unscaledDeltaTime;
                float falloff = _shakeDuration > 0f ? Mathf.Clamp01(_shakeTime / _shakeDuration) : 0f;
                float amount = _shakeMagnitude * falloff;
                offset = new Vector3(Random.Range(-amount, amount), Random.Range(-amount, amount), 0f);
            }

            transform.position = _smoothedPosition + offset;
        }

        public void SetRoom(Room room)
        {
            _currentRoom = room;
        }

        public void SnapToRoom(Room room)
        {
            _currentRoom = room;
            _smoothedPosition = GetDesiredPosition();
            _velocity = Vector3.zero;
            transform.position = _smoothedPosition;
        }

        /// <summary>Sacudida corta; se acumula quedándose con la mayor magnitud.</summary>
        public static void Shake(float duration = 0.2f, float magnitude = 0.12f)
        {
            if (Instance == null)
                return;

            Instance._shakeDuration = Mathf.Max(Instance._shakeDuration, duration);
            Instance._shakeTime = Mathf.Max(Instance._shakeTime, duration);
            Instance._shakeMagnitude = Mathf.Max(Instance._shakeMagnitude, magnitude);
        }

        private Vector3 GetDesiredPosition()
        {
            Vector3 basePosition = _currentRoom != null
                ? (Vector3)_currentRoom.Center
                : (target != null ? target.position : transform.position);

            if (followPlayerWithinRoom && target != null && _currentRoom != null)
            {
                Vector2 desired = (Vector2)target.position + followOffset;
                Rect bounds = _currentRoom.WorldBounds;

                float halfHeight = _camera.orthographicSize;
                float halfWidth = halfHeight * _camera.aspect;

                float minX = bounds.xMin + halfWidth;
                float maxX = bounds.xMax - halfWidth;
                float minY = bounds.yMin + halfHeight;
                float maxY = bounds.yMax - halfHeight;

                desired.x = minX <= maxX ? Mathf.Clamp(desired.x, minX, maxX) : bounds.center.x;
                desired.y = minY <= maxY ? Mathf.Clamp(desired.y, minY, maxY) : bounds.center.y;

                return new Vector3(desired.x, desired.y, transform.position.z);
            }

            return new Vector3(basePosition.x, basePosition.y, transform.position.z);
        }
    }
}
