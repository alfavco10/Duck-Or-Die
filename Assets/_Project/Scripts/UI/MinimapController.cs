using System.Collections.Generic;
using DuckOrDie.Dungeon;
using UnityEngine;
using UnityEngine.UI;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Minimapa lógico estilo Isaac.
    /// - Sala actual: amarillo/blanco.
    /// - Salas visitadas: gris (jefe rojo, tesoro dorado).
    /// - Salas adyacentes descubiertas: gris oscuro.
    /// - Salas no exploradas: ocultas.
    /// </summary>
    public class MinimapController : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private DungeonGenerator dungeon;
        [SerializeField] private RectTransform cellContainer;
        [SerializeField] private Image cellPrefab;

        [Header("Layout")]
        [SerializeField, Min(2f)] private float cellSize = 14f;
        [SerializeField, Min(0f)] private float cellSpacing = 2f;

        [Header("Colores")]
        [SerializeField] private Color currentRoomColor = new Color(1f, 0.95f, 0.4f, 1f);
        [SerializeField] private Color visitedRoomColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        [SerializeField] private Color discoveredRoomColor = new Color(0.35f, 0.35f, 0.35f, 1f);
        [SerializeField] private Color hiddenRoomColor = new Color(0f, 0f, 0f, 0f);
        [SerializeField] private Color bossRoomColor = new Color(0.9f, 0.2f, 0.2f, 1f);
        [SerializeField] private Color treasureRoomColor = new Color(1f, 0.8f, 0.1f, 1f);
        [SerializeField] private Color shopRoomColor = new Color(0.35f, 0.95f, 0.5f, 1f);

        [Header("Iconos (opcional)")]
        [SerializeField] private Sprite bossIcon;
        [SerializeField] private Sprite treasureIcon;
        [SerializeField] private Sprite startIcon;
        [SerializeField] private Sprite shopIcon;

        private class MinimapCell
        {
            public Image Background;
            public Image Icon;
        }

        private readonly Dictionary<Vector2Int, MinimapCell> _cells =
            new Dictionary<Vector2Int, MinimapCell>();

        private DungeonGenerator _dungeon;
        private MinimapCell _currentCell;

        private void Update()
        {
            if (_currentCell == null || _currentCell.Background == null)
                return;

            float pulse = 1f + Mathf.Sin(Time.unscaledTime * 3.2f) * 0.08f;
            _currentCell.Background.rectTransform.localScale = Vector3.one * pulse;
        }

        private void Awake()
        {
            _dungeon = dungeon != null ? dungeon : FindAnyObjectByType<DungeonGenerator>();

            if (cellContainer == null)
                cellContainer = transform as RectTransform;
        }

        private void OnEnable()
        {
            if (_dungeon == null)
                _dungeon = dungeon != null ? dungeon : FindAnyObjectByType<DungeonGenerator>();

            if (_dungeon == null)
                return;

            _dungeon.OnDungeonGenerated += Build;
            _dungeon.OnRoomEntered += HandleRoomEntered;
        }

        private void Start()
        {
            if (_dungeon != null && _dungeon.RoomList.Count > 0 && _cells.Count == 0)
                Build();
        }

        private void OnDisable()
        {
            if (_dungeon == null)
                return;

            _dungeon.OnDungeonGenerated -= Build;
            _dungeon.OnRoomEntered -= HandleRoomEntered;
        }

        private void HandleRoomEntered(DungeonRoomData data)
        {
            Refresh();
        }

        /// <summary>
        /// Construye las celdas visuales a partir de la lista de salas.
        /// Se llama al terminar la generación.
        /// </summary>
        public void Build()
        {
            if (_dungeon == null || cellContainer == null || cellPrefab == null)
            {
                Debug.LogWarning("[MinimapController] Faltan referencias (dungeon / cellContainer / cellPrefab).", this);
                return;
            }

            foreach (Transform child in cellContainer)
                Destroy(child.gameObject);

            _cells.Clear();

            if (_dungeon.RoomList.Count == 0)
                return;

            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;

            foreach (DungeonRoomData room in _dungeon.RoomList)
            {
                minX = Mathf.Min(minX, room.GridPosition.x);
                minY = Mathf.Min(minY, room.GridPosition.y);
                maxX = Mathf.Max(maxX, room.GridPosition.x);
                maxY = Mathf.Max(maxY, room.GridPosition.y);
            }

            Vector2 center = new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
            float step = cellSize + cellSpacing;

            foreach (DungeonRoomData room in _dungeon.RoomList)
            {
                Image cell = Instantiate(cellPrefab, cellContainer);
                RectTransform rect = cell.rectTransform;

                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(cellSize, cellSize);
                rect.anchoredPosition = new Vector2(
                    (room.GridPosition.x - center.x) * step,
                    (room.GridPosition.y - center.y) * step);

                Transform iconTransform = cell.transform.Find("Icon");
                Image icon = iconTransform != null ? iconTransform.GetComponent<Image>() : null;
                if (icon != null)
                    icon.enabled = false;

                _cells[room.GridPosition] = new MinimapCell
                {
                    Background = cell,
                    Icon = icon
                };
            }

            Refresh();
        }

        public void Refresh()
        {
            if (_dungeon == null)
                return;

            DungeonRoomData current = _dungeon.CurrentRoom != null ? _dungeon.CurrentRoom.Data : null;
            _currentCell = null;

            foreach (KeyValuePair<Vector2Int, MinimapCell> pair in _cells)
            {
                if (!_dungeon.Rooms.TryGetValue(pair.Key, out DungeonRoomData room))
                    continue;

                MinimapCell cell = pair.Value;
                if (cell.Background == null)
                    continue;

                cell.Background.rectTransform.localScale = Vector3.one;
                bool discovered = room.IsVisited || IsDiscovered(room);

                if (!discovered)
                {
                    cell.Background.color = hiddenRoomColor;
                    cell.Background.enabled = false;

                    if (cell.Icon != null)
                        cell.Icon.enabled = false;

                    continue;
                }

                cell.Background.enabled = true;

                bool isCurrent = room == current;

                // La sala actual siempre manda (blanco/amarillo), incluso si es
                // jefe o tesoro. Las especiales ya visitadas usan su color.
                Color color;
                if (isCurrent)
                    color = currentRoomColor;
                else if (room.IsVisited && room.Type == RoomType.Boss)
                    color = bossRoomColor;
                else if (room.IsVisited && room.Type == RoomType.Treasure)
                    color = treasureRoomColor;
                else if (room.IsVisited && room.Type == RoomType.Shop)
                    color = shopRoomColor;
                else
                    color = room.IsVisited ? visitedRoomColor : discoveredRoomColor;

                if (isCurrent)
                    _currentCell = cell;

                cell.Background.color = color;
                UpdateIcon(cell, room);
            }
        }

        private void UpdateIcon(MinimapCell cell, DungeonRoomData room)
        {
            if (cell.Icon == null)
                return;

            Sprite sprite = null;

            if (room.IsVisited)
            {
                if (room.Type == RoomType.Boss)
                    sprite = bossIcon;
                else if (room.Type == RoomType.Treasure)
                    sprite = treasureIcon;
                else if (room.Type == RoomType.Shop)
                    sprite = shopIcon;
                else if (room.Type == RoomType.Start)
                    sprite = startIcon;
            }

            cell.Icon.enabled = sprite != null;
            if (sprite != null)
                cell.Icon.sprite = sprite;
        }

        private bool IsDiscovered(DungeonRoomData room)
        {
            foreach (DoorDirection direction in room.Connections)
            {
                Vector2Int neighborPosition = room.GridPosition + direction.ToVector();

                if (_dungeon.Rooms.TryGetValue(neighborPosition, out DungeonRoomData neighbor) &&
                    neighbor.IsVisited)
                    return true;
            }

            return false;
        }
    }
}
