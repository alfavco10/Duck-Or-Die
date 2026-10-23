using System;
using System.Collections;
using System.Collections.Generic;
using DuckOrDie.CameraSystem;
using DuckOrDie.Core;
using DuckOrDie.Items;
using DuckOrDie.Player;
using DuckOrDie.UI;
using UnityEngine;

namespace DuckOrDie.Dungeon
{
    /// <summary>
    /// Genera una mazmorra conectada por expansión de frontera sobre una
    /// cuadrícula. Añade progresión por pisos, sala de tesoro con llave,
    /// tienda, puertas selladas en callejones sin salida y un jefe por piso.
    /// </summary>
    public class DungeonGenerator : MonoBehaviour
    {
        public static DungeonGenerator Instance { get; private set; }

        private static readonly string[] FloorNames =
        {
            "EL SÓTANO",
            "LAS CUEVAS",
            "LA FORJA",
            "EL VIENTRE",
            "EL VACÍO"
        };

        [Header("Generación")]
        [Tooltip("0 = semilla aleatoria por partida.")]
        [SerializeField] private int seed = 0;
        [SerializeField, Min(6)] private int roomCount = 11;
        [Tooltip("Probabilidad de crear conexiones extra (bucles).")]
        [SerializeField, Range(0f, 0.5f)] private float loopChance = 0.14f;
        [Tooltip("Separación entre centros de sala. Debe ser >= tamaño de sala.")]
        [SerializeField] private Vector2 roomSpacing = new Vector2(20f, 12f);
        [SerializeField] private bool generateOnStart = true;
        [SerializeField, Min(1)] private int maxFloors = 5;

        [Header("Prefabs de sala")]
        [SerializeField] private Room startRoomPrefab;
        [SerializeField] private Room combatRoomPrefab;
        [SerializeField] private Room treasureRoomPrefab;
        [SerializeField] private Room shopRoomPrefab;
        [SerializeField] private Room bossRoomPrefab;
        [SerializeField] private Door doorPrefab;
        [SerializeField] private GameObject sealedDoorPrefab;

        [Header("Enemigos")]
        [SerializeField] private GameObject[] enemyPrefabs;
        [SerializeField] private GameObject[] bossPrefabs;
        [SerializeField] private GameObject[] obstaclePrefabs;

        [Header("Tesoro y tienda")]
        [SerializeField] private PassiveItemData[] treasureItems;
        [SerializeField] private ActiveItemData[] activeTreasureItems;
        [SerializeField] private PassiveItemData[] shopPassiveItems;
        [SerializeField] private ActiveItemData[] shopActiveItems;

        [Header("Referencias")]
        [SerializeField] private Transform player;
        [SerializeField] private CameraController cameraController;

        private readonly Dictionary<Vector2Int, DungeonRoomData> _rooms =
            new Dictionary<Vector2Int, DungeonRoomData>();

        private readonly List<DungeonRoomData> _roomList = new List<DungeonRoomData>();
        private System.Random _rng;
        private bool _generated;
        private bool _advancing;
        private int _runSeed;
        private int _floor = 1;

        public IReadOnlyDictionary<Vector2Int, DungeonRoomData> Rooms => _rooms;
        public IReadOnlyList<DungeonRoomData> RoomList => _roomList;
        public Room CurrentRoom { get; private set; }
        public int Floor => _floor;
        public int MaxFloors => maxFloors;
        public string FloorName => GetFloorName(_floor);
        public bool IsAdvancing => _advancing;

        public event Action<DungeonRoomData> OnRoomEntered;
        public event Action OnDungeonGenerated;
        public event Action<int> OnFloorGenerated;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Start()
        {
            if (generateOnStart)
                Generate();
        }

        private void Update()
        {
            if (!_generated || _advancing || player == null)
                return;

            Vector2Int cell = WorldToCell(player.position);
            if (!_rooms.TryGetValue(cell, out DungeonRoomData data) || data.RoomInstance == null)
                return;

            if (data.RoomInstance == CurrentRoom)
                return;

            if (!data.RoomInstance.WorldBounds.Contains((Vector2)player.position))
                return;

            NotifyPlayerEnteredRoom(data.RoomInstance);
        }

        [ContextMenu("Generar mazmorra (Play Mode)")]
        private void GenerateFromContextMenu()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[DungeonGenerator] Entra en Play Mode para generar la mazmorra.", this);
                return;
            }

            _floor = 1;
            _runSeed = seed != 0 ? seed : UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            Generate();
        }

        public static string GetFloorName(int floor)
        {
            int index = Mathf.Clamp(floor - 1, 0, FloorNames.Length - 1);
            return FloorNames[index];
        }

        /// <summary>Genera el piso actual desde cero (normalmente el 1).</summary>
        public void Generate()
        {
            if (startRoomPrefab == null || combatRoomPrefab == null)
            {
                Debug.LogError("[DungeonGenerator] Asigna al menos startRoomPrefab y combatRoomPrefab.", this);
                return;
            }

            if (doorPrefab == null)
                Debug.LogError("[DungeonGenerator] No hay doorPrefab: las salas no tendrán puertas.", this);

            if (_runSeed == 0)
                _runSeed = seed != 0 ? seed : UnityEngine.Random.Range(int.MinValue, int.MaxValue);

            Clear();
            GenerateFloorContent();
        }

        private void GenerateFloorContent()
        {
            _rng = new System.Random(unchecked(_runSeed + _floor * 7919));

            BuildLayout();
            AssignSpecialRooms();
            InstantiateRooms();
            BuildDoors();
            SetupKeyDoors();
            SetupTreasure();
            SetupShop();
            PlacePlayerAtStart();

            _generated = true;

            if (GameManager.HasInstance)
                GameManager.Instance.SetFloor(_floor);

            OnFloorGenerated?.Invoke(_floor);
            OnDungeonGenerated?.Invoke();

            if (FloorTitleCard.Instance != null)
                FloorTitleCard.Instance.Show(_floor, FloorName);
        }

        /// <summary>Llamado por la trampilla del jefe.</summary>
        public void RequestAdvanceFloor(bool finalFloor)
        {
            if (_advancing)
                return;

            bool isLast = finalFloor || _floor >= maxFloors;
            StartCoroutine(isLast ? VictoryRoutine() : AdvanceFloorRoutine());
        }

        private IEnumerator AdvanceFloorRoutine()
        {
            _advancing = true;

            if (ScreenFade.Instance != null)
                yield return ScreenFade.Instance.FadeOutRoutine(0.4f);

            Clear();
            // Deja que Unity destruya las salas antiguas antes de crear las nuevas.
            yield return null;

            _floor++;
            GenerateFloorContent();

            if (ScreenFade.Instance != null)
                yield return ScreenFade.Instance.FadeInRoutine(0.55f);

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.FloorTransition, 0.9f);

            _advancing = false;
        }

        private IEnumerator VictoryRoutine()
        {
            _advancing = true;

            if (ScreenFade.Instance != null)
                yield return ScreenFade.Instance.FadeOutRoutine(0.6f);

            if (AudioManager.HasInstance)
            {
                AudioManager.Instance.PlaySfx(Sfx.Victory, 1f);
                AudioManager.Instance.PlayMusic(MusicTrack.Victory);
            }

            if (GameManager.HasInstance)
                GameManager.Instance.WinRun();

            if (ScreenFade.Instance != null)
                yield return ScreenFade.Instance.FadeInRoutine(0.5f);

            _advancing = false;
        }

        /// <summary>
        /// Llamado por Room/Door cuando el jugador cambia de habitación.
        /// </summary>
        public void NotifyPlayerEnteredRoom(Room room)
        {
            if (room == null || room == CurrentRoom)
                return;

            CurrentRoom = room;

            if (cameraController != null)
                cameraController.SetRoom(room);

            room.Enter();
            OnRoomEntered?.Invoke(room.Data);
        }

        // ---------------- LAYOUT ----------------

        private void BuildLayout()
        {
            DungeonRoomData start = new DungeonRoomData
            {
                GridPosition = Vector2Int.zero,
                Type = RoomType.Start,
                DistanceFromStart = 0
            };

            _rooms.Add(Vector2Int.zero, start);
            _roomList.Add(start);

            List<Vector2Int> frontier = new List<Vector2Int>();
            AddFrontier(start.GridPosition, frontier);

            int targetCount = Mathf.Clamp(roomCount + (_floor - 1) * 2, 8, 18);
            int guard = 0;

            while (_roomList.Count < targetCount && frontier.Count > 0 && guard++ < 500)
            {
                int index = _rng.Next(frontier.Count);
                Vector2Int position = frontier[index];
                frontier.RemoveAt(index);

                if (_rooms.ContainsKey(position))
                    continue;

                List<DungeonRoomData> existingNeighbors = GetExistingNeighbors(position);
                if (existingNeighbors.Count == 0)
                    continue;

                DungeonRoomData parent = existingNeighbors[_rng.Next(existingNeighbors.Count)];

                DungeonRoomData room = new DungeonRoomData
                {
                    GridPosition = position,
                    Type = RoomType.Combat
                };

                _rooms.Add(position, room);
                _roomList.Add(room);
                ConnectRooms(parent, room);

                // Conexiones extra para evitar que la mazmorra sea un árbol puro.
                for (int i = 0; i < existingNeighbors.Count; i++)
                {
                    DungeonRoomData other = existingNeighbors[i];
                    if (other == parent || _rng.NextDouble() >= loopChance)
                        continue;

                    if (AreConnected(room, other))
                        continue;

                    ConnectRooms(room, other);
                }

                AddFrontier(position, frontier);
            }
        }

        private void AddFrontier(Vector2Int position, List<Vector2Int> frontier)
        {
            foreach (DoorDirection direction in DoorDirectionExtensions.All)
            {
                Vector2Int neighbor = position + direction.ToVector();
                if (!_rooms.ContainsKey(neighbor) && !frontier.Contains(neighbor))
                    frontier.Add(neighbor);
            }
        }

        private List<DungeonRoomData> GetExistingNeighbors(Vector2Int position)
        {
            List<DungeonRoomData> neighbors = new List<DungeonRoomData>(4);

            foreach (DoorDirection direction in DoorDirectionExtensions.All)
            {
                Vector2Int neighborPosition = position + direction.ToVector();
                if (_rooms.TryGetValue(neighborPosition, out DungeonRoomData neighbor))
                    neighbors.Add(neighbor);
            }

            return neighbors;
        }

        private void ConnectRooms(DungeonRoomData from, DungeonRoomData to)
        {
            DoorDirection direction = DirectionBetween(from.GridPosition, to.GridPosition);
            from.Connect(direction);
            to.Connect(direction.Opposite());
        }

        private bool AreConnected(DungeonRoomData a, DungeonRoomData b)
        {
            DoorDirection direction = DirectionBetween(a.GridPosition, b.GridPosition);
            return a.HasConnection(direction);
        }

        private DoorDirection DirectionBetween(Vector2Int from, Vector2Int to)
        {
            Vector2Int delta = to - from;

            if (delta == Vector2Int.up) return DoorDirection.North;
            if (delta == Vector2Int.right) return DoorDirection.East;
            if (delta == Vector2Int.down) return DoorDirection.South;
            if (delta == Vector2Int.left) return DoorDirection.West;

            return DoorDirection.North;
        }

        // ---------------- SALAS ESPECIALES ----------------

        private void AssignSpecialRooms()
        {
            CalculateDistances();

            DungeonRoomData start = _rooms[Vector2Int.zero];
            DungeonRoomData boss = null;

            foreach (DungeonRoomData room in _roomList)
            {
                if (room == start)
                    continue;

                if (boss == null || room.DistanceFromStart > boss.DistanceFromStart)
                    boss = room;
            }

            if (boss != null)
                boss.Type = RoomType.Boss;

            List<DungeonRoomData> deadEnds = new List<DungeonRoomData>();
            foreach (DungeonRoomData room in _roomList)
            {
                if (room == start || room == boss)
                    continue;

                if (room.Connections.Count == 1)
                    deadEnds.Add(room);
            }

            deadEnds.Sort((a, b) => b.DistanceFromStart.CompareTo(a.DistanceFromStart));

            DungeonRoomData treasure = deadEnds.Count > 0 ? deadEnds[0] : null;
            if (treasure == null)
            {
                foreach (DungeonRoomData room in _roomList)
                {
                    if (room == start || room == boss)
                        continue;

                    if (treasure == null || room.DistanceFromStart > treasure.DistanceFromStart)
                        treasure = room;
                }
            }

            if (treasure != null)
                treasure.Type = RoomType.Treasure;

            // Tienda: otro callejón sin salida, o la sala más lejana libre.
            DungeonRoomData shop = null;
            foreach (DungeonRoomData room in deadEnds)
            {
                if (room != treasure)
                {
                    shop = room;
                    break;
                }
            }

            if (shop == null)
            {
                foreach (DungeonRoomData room in _roomList)
                {
                    if (room == start || room == boss || room == treasure)
                        continue;

                    if (shop == null || room.DistanceFromStart > shop.DistanceFromStart)
                        shop = room;
                }
            }

            if (shop != null)
                shop.Type = RoomType.Shop;
        }

        private void CalculateDistances()
        {
            foreach (DungeonRoomData room in _roomList)
                room.DistanceFromStart = int.MaxValue;

            DungeonRoomData start = _rooms[Vector2Int.zero];
            start.DistanceFromStart = 0;

            Queue<DungeonRoomData> queue = new Queue<DungeonRoomData>();
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                DungeonRoomData current = queue.Dequeue();

                foreach (DoorDirection direction in current.Connections)
                {
                    Vector2Int neighborPosition = current.GridPosition + direction.ToVector();
                    if (!_rooms.TryGetValue(neighborPosition, out DungeonRoomData neighbor))
                        continue;

                    int newDistance = current.DistanceFromStart + 1;
                    if (neighbor.DistanceFromStart <= newDistance)
                        continue;

                    neighbor.DistanceFromStart = newDistance;
                    queue.Enqueue(neighbor);
                }
            }
        }

        // ---------------- INSTANCIACIÓN ----------------

        private void InstantiateRooms()
        {
            foreach (DungeonRoomData data in _roomList)
            {
                Room prefab = GetRoomPrefab(data.Type);
                if (prefab == null)
                {
                    Debug.LogError($"[DungeonGenerator] No hay prefab para la sala {data.Type}.", this);
                    continue;
                }

                Vector3 worldPosition = new Vector3(
                    data.GridPosition.x * roomSpacing.x,
                    data.GridPosition.y * roomSpacing.y,
                    0f);

                Room instance = Instantiate(prefab, worldPosition, Quaternion.identity, transform);
                instance.name = $"Room_{data.Type}_{data.GridPosition.x}_{data.GridPosition.y}";

                data.RoomInstance = instance;
                instance.Initialize(data);
                instance.Configure(this, _floor, enemyPrefabs, bossPrefabs, obstaclePrefabs);
            }
        }

        private Room GetRoomPrefab(RoomType type)
        {
            switch (type)
            {
                case RoomType.Start:
                    return startRoomPrefab != null ? startRoomPrefab : combatRoomPrefab;
                case RoomType.Treasure:
                    return treasureRoomPrefab != null ? treasureRoomPrefab : combatRoomPrefab;
                case RoomType.Shop:
                    return shopRoomPrefab != null ? shopRoomPrefab : combatRoomPrefab;
                case RoomType.Boss:
                    return bossRoomPrefab != null ? bossRoomPrefab : combatRoomPrefab;
                default:
                    return combatRoomPrefab;
            }
        }

        private void BuildDoors()
        {
            if (doorPrefab == null)
                return;

            foreach (DungeonRoomData data in _roomList)
            {
                Room room = data.RoomInstance;
                if (room == null)
                    continue;

                foreach (DoorDirection direction in DoorDirectionExtensions.All)
                {
                    Transform anchor = room.GetDoorAnchor(direction);
                    if (anchor == null)
                    {
                        Debug.LogWarning($"[DungeonGenerator] Falta el ancla {direction} en {room.name}.", room);
                        continue;
                    }

                    if (data.HasConnection(direction))
                    {
                        Door door = Instantiate(doorPrefab, anchor.position, anchor.rotation, room.transform);
                        door.name = $"Door_{direction}";
                        door.Initialize(direction, room, this);
                        room.RegisterDoor(direction, door);
                    }
                    else if (sealedDoorPrefab != null)
                    {
                        // Callejón sin salida: se tapa el hueco con una puerta
                        // sellada para que el jugador no pueda abandonar el mapa.
                        GameObject sealedDoor = Instantiate(
                            sealedDoorPrefab,
                            anchor.position,
                            anchor.rotation,
                            room.transform);

                        sealedDoor.name = $"SealedDoor_{direction}";
                    }
                }
            }

            // Enlaza cada puerta con la opuesta del vecino.
            foreach (DungeonRoomData data in _roomList)
            {
                Room room = data.RoomInstance;
                if (room == null)
                    continue;

                foreach (DoorDirection direction in data.Connections)
                {
                    Vector2Int neighborPosition = data.GridPosition + direction.ToVector();
                    if (!_rooms.TryGetValue(neighborPosition, out DungeonRoomData neighbor) ||
                        neighbor.RoomInstance == null)
                        continue;

                    Door door = room.GetDoor(direction);
                    Door target = neighbor.RoomInstance.GetDoor(direction.Opposite());

                    if (door != null && target != null)
                        door.SetTarget(target);
                }
            }
        }

        private void SetupKeyDoors()
        {
            foreach (DungeonRoomData data in _roomList)
            {
                Room room = data.RoomInstance;
                if (room == null)
                    continue;

                foreach (DoorDirection direction in data.Connections)
                {
                    Vector2Int neighborPosition = data.GridPosition + direction.ToVector();
                    if (!_rooms.TryGetValue(neighborPosition, out DungeonRoomData neighbor))
                        continue;

                    if (data.Type != RoomType.Treasure && neighbor.Type != RoomType.Treasure)
                        continue;

                    room.GetDoor(direction)?.SetKeyLocked(true);
                }
            }
        }

        private void SetupTreasure()
        {
            foreach (DungeonRoomData data in _roomList)
            {
                if (data.Type != RoomType.Treasure || data.RoomInstance == null)
                    continue;

                ItemPedestal pedestal = data.RoomInstance.ItemPedestal;
                if (pedestal == null)
                {
                    Debug.LogWarning(
                        $"[DungeonGenerator] La sala de tesoro {data.RoomInstance.name} no tiene ItemPedestal.",
                        data.RoomInstance);
                    continue;
                }

                bool useActive = activeTreasureItems != null && activeTreasureItems.Length > 0 &&
                                 _rng.NextDouble() < 0.28;

                if (useActive)
                {
                    ActiveItemData active = activeTreasureItems[_rng.Next(activeTreasureItems.Length)];
                    pedestal.SetActive(active);
                }
                else if (treasureItems != null && treasureItems.Length > 0)
                {
                    PassiveItemData passive = treasureItems[_rng.Next(treasureItems.Length)];
                    pedestal.SetPassive(passive);
                }
            }
        }

        private void SetupShop()
        {
            foreach (DungeonRoomData data in _roomList)
            {
                if (data.Type != RoomType.Shop || data.RoomInstance == null)
                    continue;

                ShopItem[] items = data.RoomInstance.ShopItems;
                if (items == null || items.Length == 0)
                    continue;

                int basePrice = 12 + (_floor - 1) * 4;

                for (int i = 0; i < items.Length; i++)
                {
                    if (items[i] == null)
                        continue;

                    bool hasActive = shopActiveItems != null && shopActiveItems.Length > 0 && _rng.NextDouble() < 0.3;

                    if (hasActive)
                    {
                        ActiveItemData active = shopActiveItems[_rng.Next(shopActiveItems.Length)];
                        items[i].SetItem(null, active, basePrice + _rng.Next(0, 6));
                    }
                    else if (shopPassiveItems != null && shopPassiveItems.Length > 0)
                    {
                        PassiveItemData passive = shopPassiveItems[_rng.Next(shopPassiveItems.Length)];
                        items[i].SetItem(passive, null, basePrice + _rng.Next(0, 6));
                    }
                    else if (treasureItems != null && treasureItems.Length > 0)
                    {
                        PassiveItemData passive = treasureItems[_rng.Next(treasureItems.Length)];
                        items[i].SetItem(passive, null, basePrice + _rng.Next(0, 6));
                    }
                }
            }
        }

        private void PlacePlayerAtStart()
        {
            if (!_rooms.TryGetValue(Vector2Int.zero, out DungeonRoomData data) || data.RoomInstance == null)
                return;

            Room startRoom = data.RoomInstance;
            Vector2 spawnPosition = startRoom.PlayerSpawnPoint != null
                ? (Vector2)startRoom.PlayerSpawnPoint.position
                : startRoom.Center;

            if (player != null)
            {
                PlayerController controller = player.GetComponent<PlayerController>();
                if (controller != null)
                    controller.TeleportTo(spawnPosition);
                else
                    player.position = spawnPosition;
            }

            CurrentRoom = startRoom;

            if (cameraController != null)
                cameraController.SnapToRoom(startRoom);

            startRoom.Enter();
            OnRoomEntered?.Invoke(data);
        }

        private Vector2Int WorldToCell(Vector2 worldPosition)
        {
            float spacingX = Mathf.Max(0.1f, roomSpacing.x);
            float spacingY = Mathf.Max(0.1f, roomSpacing.y);

            return new Vector2Int(
                Mathf.RoundToInt(worldPosition.x / spacingX),
                Mathf.RoundToInt(worldPosition.y / spacingY));
        }

        private void Clear()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = transform.GetChild(i).gameObject;

                if (player != null && child == player.gameObject)
                    continue;

                if (cameraController != null && child == cameraController.gameObject)
                    continue;

                if (Application.isPlaying)
                    Destroy(child);
                else
                    DestroyImmediate(child);
            }

            _rooms.Clear();
            _roomList.Clear();
            CurrentRoom = null;
            _generated = false;
        }
    }
}
