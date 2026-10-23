using System.Collections;
using System.Collections.Generic;
using DuckOrDie.CameraSystem;
using DuckOrDie.Core;
using DuckOrDie.Enemies;
using DuckOrDie.Items;
using UnityEngine;

namespace DuckOrDie.Dungeon
{
    /// <summary>
    /// Representación física de una sala. Gestiona puertas, enemigos,
    /// obstáculos, recompensas y el estado de "sala limpia".
    /// El origen del prefab debe estar en el centro de la sala.
    /// </summary>
    public class Room : MonoBehaviour
    {
        [Header("Dimensiones")]
        [SerializeField] private Vector2 roomSize = new Vector2(18f, 10f);

        [Header("Anclas")]
        [SerializeField] private Transform centerPoint;
        [SerializeField] private Transform playerSpawnPoint;
        [SerializeField] private Transform northDoorAnchor;
        [SerializeField] private Transform southDoorAnchor;
        [SerializeField] private Transform eastDoorAnchor;
        [SerializeField] private Transform westDoorAnchor;

        [Header("Combate")]
        [SerializeField] private Transform[] enemySpawnPoints;
        [SerializeField] private GameObject[] enemyPrefabs;
        [SerializeField, Min(0)] private int minEnemies = 2;
        [SerializeField, Min(0)] private int maxEnemies = 4;
        [SerializeField] private GameObject[] bossPrefabs;
        [SerializeField] private GameObject spawnEffectPrefab;

        [Header("Contenido")]
        [SerializeField] private ItemPedestal itemPedestal;
        [SerializeField] private ShopItem[] shopItems;
        [SerializeField] private GameObject floorHatchPrefab;
        [SerializeField] private GameObject bossRewardHeart;
        [SerializeField] private GameObject bossRewardCoin;

        [Header("Obstáculos")]
        [SerializeField, Min(0)] private int minObstacles = 1;
        [SerializeField, Min(0)] private int maxObstacles = 3;

        [Header("Tema")]
        [SerializeField] private SpriteRenderer floorRenderer;
        [SerializeField] private SpriteRenderer[] wallRenderers;
        [SerializeField] private SpriteRenderer carpetRenderer;

        private static readonly Color[] FloorTints =
        {
            new Color(0.88f, 0.92f, 1f),
            new Color(0.72f, 1f, 0.86f),
            new Color(1f, 0.86f, 0.7f),
            new Color(1f, 0.72f, 0.76f),
            new Color(0.8f, 0.76f, 1f)
        };

        private readonly Dictionary<DoorDirection, Door> _doors = new Dictionary<DoorDirection, Door>();
        private readonly List<EnemyHealth> _aliveEnemies = new List<EnemyHealth>();

        private DungeonGenerator _generator;
        private GameObject[] _enemyPool;
        private GameObject[] _bossPool;
        private GameObject[] _obstaclePool;
        private int _floor = 1;
        private bool _combatStarted;
        private bool _clearCheckPending;
        private bool _rewardsSpawned;

        public DungeonRoomData Data { get; private set; }
        public RoomType Type => Data != null ? Data.Type : RoomType.Combat;
        public bool IsCleared => Data != null && Data.IsCleared;
        public bool IsVisited => Data != null && Data.IsVisited;
        public ItemPedestal ItemPedestal => itemPedestal;
        public ShopItem[] ShopItems => shopItems;

        public Vector2 Center => centerPoint != null ? (Vector2)centerPoint.position : (Vector2)transform.position;
        public Transform PlayerSpawnPoint => playerSpawnPoint;
        public Vector2 Size => roomSize;
        public int Floor => _floor;

        public bool CanUnlockKeyDoors =>
            Type != RoomType.Combat && Type != RoomType.Boss || IsCleared;

        public Rect WorldBounds
        {
            get
            {
                Vector2 origin = Center - roomSize * 0.5f;
                return new Rect(origin, roomSize);
            }
        }

        public event System.Action<Room> OnCleared;

        public void Initialize(DungeonRoomData data)
        {
            Data = data;
        }

        /// <summary>
        /// Inyección del generador: piso actual, pools de enemigos/bosses y
        /// obstáculos. Se llama justo después de instanciar la sala.
        /// </summary>
        public void Configure(
            DungeonGenerator generator,
            int floor,
            GameObject[] enemyPool,
            GameObject[] bossPool,
            GameObject[] obstaclePool)
        {
            _generator = generator;
            _floor = Mathf.Max(1, floor);
            _enemyPool = enemyPool;
            _bossPool = bossPool;
            _obstaclePool = obstaclePool;

            ApplyTheme();
        }

        // ---------------- PUERTAS ----------------

        public Transform GetDoorAnchor(DoorDirection direction)
        {
            switch (direction)
            {
                case DoorDirection.North: return northDoorAnchor;
                case DoorDirection.South: return southDoorAnchor;
                case DoorDirection.East: return eastDoorAnchor;
                case DoorDirection.West: return westDoorAnchor;
                default: return null;
            }
        }

        public void RegisterDoor(DoorDirection direction, Door door)
        {
            _doors[direction] = door;
        }

        public Door GetDoor(DoorDirection direction)
        {
            return _doors.TryGetValue(direction, out Door door) ? door : null;
        }

        public void LockDoors()
        {
            foreach (Door door in _doors.Values)
                door.SetOpen(false);
        }

        public void UnlockDoors()
        {
            foreach (Door door in _doors.Values)
                door.SetOpen(true);
        }

        // ---------------- ENTRADA / COMBATE ----------------

        public void Enter()
        {
            if (Data == null)
                return;

            bool firstVisit = !Data.IsVisited;
            Data.IsVisited = true;

            if (!Data.IsCleared && RequiresCombat())
            {
                if (IsCleared)
                    UnlockDoors();
                else
                    StartCombat();
            }
            else
            {
                UnlockDoors();
            }

            if (firstVisit && Type == RoomType.Boss && AudioManager.HasInstance)
                AudioManager.Instance.PlayMusic(MusicTrack.Boss);
        }

        private bool RequiresCombat()
        {
            return Type == RoomType.Combat || Type == RoomType.Boss;
        }

        private void StartCombat()
        {
            LockDoors();

            if (_combatStarted)
                return;

            _combatStarted = true;
            StartCoroutine(StartCombatRoutine());
        }

        private IEnumerator StartCombatRoutine()
        {
            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.DoorClose, 0.8f, 0.9f);

            // Pequeña pausa dramática antes de que aparezcan los enemigos.
            yield return new WaitForSeconds(0.35f);

            if (Type == RoomType.Boss && AudioManager.HasInstance)
            {
                AudioManager.Instance.PlayMusic(MusicTrack.Boss);
                AudioManager.Instance.PlaySfx(Sfx.BossSlam, 0.65f, 0.8f);
            }

            SpawnEnemies();
            SpawnObstacles();

            if (_aliveEnemies.Count == 0)
                ClearRoom();
        }

        private void SpawnEnemies()
        {
            if (Type == RoomType.Boss)
            {
                SpawnBoss();
                return;
            }

            GameObject[] pool = BuildEnemyPool();
            if (pool.Length == 0)
            {
                Debug.LogWarning($"[Room] La sala de combate {name} no tiene enemigos disponibles.", this);
                return;
            }

            int extra = (_floor - 1) / 2;
            int min = Mathf.Max(1, minEnemies + extra);
            int max = Mathf.Max(min, maxEnemies + extra);
            int count = Random.Range(min, max + 1);
            count = Mathf.Min(count, 7);

            List<Transform> points = new List<Transform>(enemySpawnPoints ?? new Transform[0]);
            Shuffle(points);

            for (int i = 0; i < count; i++)
            {
                Vector3 position = points.Count > 0
                    ? points[i % points.Count].position
                    : Center;

                GameObject prefab = pool[Random.Range(0, pool.Length)];
                SpawnEnemy(prefab, position, 1f + (_floor - 1) * 0.3f);
            }
        }

        private GameObject[] BuildEnemyPool()
        {
            GameObject[] source = _enemyPool != null && _enemyPool.Length > 0 ? _enemyPool : enemyPrefabs;
            if (source == null || source.Length == 0)
                return new GameObject[0];

            List<GameObject> filtered = new List<GameObject>();
            foreach (GameObject prefab in source)
            {
                if (prefab == null)
                    continue;

                EnemyBrain brain = prefab.GetComponent<EnemyBrain>();
                if (brain != null && brain.MinFloor > _floor)
                    continue;

                filtered.Add(prefab);
            }

            return filtered.Count > 0 ? filtered.ToArray() : source;
        }

        private void SpawnBoss()
        {
            GameObject[] pool = _bossPool != null && _bossPool.Length > 0 ? _bossPool : bossPrefabs;
            if (pool == null || pool.Length == 0)
            {
                Debug.LogWarning($"[Room] La sala de jefe {name} no tiene bossPrefabs.", this);
                return;
            }

            int index = Mathf.Clamp(_floor - 1, 0, pool.Length - 1);
            GameObject prefab = pool[index];

            Vector3 position = enemySpawnPoints != null && enemySpawnPoints.Length > 0
                ? enemySpawnPoints[0].position
                : Center + Vector2.up * 1.5f;

            SpawnEnemy(prefab, position, 1f + (_floor - 1) * 0.15f);
        }

        private void SpawnEnemy(GameObject prefab, Vector3 position, float healthMultiplier)
        {
            if (prefab == null)
                return;

            GameObject instance = Instantiate(prefab, position, Quaternion.identity, transform);
            EnemyHealth health = instance.GetComponentInChildren<EnemyHealth>();

            if (health == null)
            {
                Debug.LogError($"[Room] El prefab de enemigo {prefab.name} no tiene EnemyHealth.", this);
                Destroy(instance);
                return;
            }

            health.ApplyFloorScaling(healthMultiplier);
            RegisterEnemy(health);

            if (spawnEffectPrefab != null)
                Instantiate(spawnEffectPrefab, position, Quaternion.identity, transform);

            StartCoroutine(PopIn(instance.transform));
        }

        private void RegisterEnemy(EnemyHealth health)
        {
            if (health == null || _aliveEnemies.Contains(health))
                return;

            _aliveEnemies.Add(health);
            health.OnDied += HandleEnemyDied;
        }

        /// <summary>Usado por Mulligan/El Duque para invocar crías.</summary>
        public void SpawnMinion(GameObject prefab, Vector3 position)
        {
            if (prefab == null)
                return;

            GameObject instance = Instantiate(prefab, position, Quaternion.identity, transform);
            EnemyHealth health = instance.GetComponentInChildren<EnemyHealth>();
            if (health == null)
            {
                Destroy(instance);
                return;
            }

            health.ApplyFloorScaling(0.75f + (_floor - 1) * 0.15f);
            RegisterEnemy(health);

            if (spawnEffectPrefab != null)
                Instantiate(spawnEffectPrefab, position, Quaternion.identity, transform);

            StartCoroutine(PopIn(instance.transform));
        }

        private IEnumerator PopIn(Transform target)
        {
            if (target == null)
                yield break;

            Vector3 finalScale = target.localScale;
            target.localScale = Vector3.zero;
            float t = 0f;
            const float duration = 0.22f;

            while (t < duration && target != null)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / duration);
                float overshoot = 1f + Mathf.Sin(k * Mathf.PI) * 0.18f;
                target.localScale = finalScale * (k * overshoot);
                yield return null;
            }

            if (target != null)
                target.localScale = finalScale;
        }

        private void SpawnObstacles()
        {
            if (Type != RoomType.Combat && Type != RoomType.Boss)
                return;

            GameObject[] pool = _obstaclePool;
            if (pool == null || pool.Length == 0)
                return;

            Vector2[] positions =
            {
                new Vector2(-6.9f, -2.8f),
                new Vector2(6.9f, 2.8f),
                new Vector2(-6.9f, 2.8f),
                new Vector2(6.9f, -2.8f),
                new Vector2(0f, 3.4f)
            };

            int count = Random.Range(minObstacles, maxObstacles + 1);
            List<int> indices = new List<int> { 0, 1, 2, 3, 4 };
            Shuffle(indices);

            int spawned = 0;
            for (int i = 0; i < indices.Count && spawned < count; i++)
            {
                int index = indices[i];

                // No bloquear la entrada del jugador ni el centro del jefe.
                if (Type == RoomType.Boss && index == 4)
                    continue;

                GameObject prefab = pool[Random.Range(0, pool.Length)];
                Instantiate(prefab, transform.position + (Vector3)positions[index], Quaternion.identity, transform);
                spawned++;
            }
        }

        private static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private void HandleEnemyDied(EnemyHealth enemy)
        {
            enemy.OnDied -= HandleEnemyDied;
            _aliveEnemies.Remove(enemy);

            if (_clearCheckPending || Data == null || Data.IsCleared)
                return;

            StartCoroutine(ClearCheckRoutine());
        }

        private IEnumerator ClearCheckRoutine()
        {
            _clearCheckPending = true;
            // Espera un frame: un enemigo puede invocar crías al morir.
            yield return null;

            _aliveEnemies.RemoveAll(health => health == null || !health.IsAlive);

            EnemyHealth[] all = GetComponentsInChildren<EnemyHealth>(true);
            foreach (EnemyHealth health in all)
            {
                if (health != null && health.IsAlive)
                    RegisterEnemy(health);
            }

            _clearCheckPending = false;

            if (_aliveEnemies.Count == 0 && _combatStarted)
                ClearRoom();
        }

        private void ClearRoom()
        {
            if (Data == null || Data.IsCleared)
                return;

            Data.IsCleared = true;
            UnlockDoors();

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.DoorOpen, 0.8f, 1.1f);

            if (GameManager.HasInstance)
                GameManager.Instance.RegisterRoomClear();

            if (Type == RoomType.Boss)
            {
                if (AudioManager.HasInstance)
                    AudioManager.Instance.PlayMusic(MusicTrack.Dungeon);

                StartCoroutine(BossDeathRoutine());
            }

            OnCleared?.Invoke(this);
        }

        private IEnumerator BossDeathRoutine()
        {
            // Cámara lenta breve para saborear la victoria.
            Time.timeScale = 0.35f;
            yield return new WaitForSecondsRealtime(0.45f);
            Time.timeScale = 1f;

            SpawnBossRewards();
        }

        private void SpawnBossRewards()
        {
            if (_rewardsSpawned)
                return;

            _rewardsSpawned = true;

            if (bossRewardHeart != null)
                Instantiate(bossRewardHeart, transform.position + new Vector3(0f, -2.8f), Quaternion.identity, transform);

            if (bossRewardCoin != null)
            {
                Instantiate(bossRewardCoin, transform.position + new Vector3(-2.6f, -2.8f), Quaternion.identity, transform);
                Instantiate(bossRewardCoin, transform.position + new Vector3(2.6f, -2.8f), Quaternion.identity, transform);
            }

            if (floorHatchPrefab != null)
            {
                GameObject hatchObject = Instantiate(
                    floorHatchPrefab,
                    transform.position,
                    Quaternion.identity,
                    transform);

                FloorHatch hatch = hatchObject.GetComponent<FloorHatch>();
                if (hatch != null && _generator != null)
                    hatch.Setup(_generator, _floor >= (_generator.MaxFloors));
            }

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.HatchOpen, 1f);

            CameraController.Shake(0.35f, 0.18f);
        }

        // ---------------- TEMA ----------------

        private void ApplyTheme()
        {
            int index = Mathf.Clamp(_floor - 1, 0, FloorTints.Length - 1);
            Color floorTint = FloorTints[index];
            Color wallTint = FloorTints[index];

            switch (Type)
            {
                case RoomType.Treasure:
                    floorTint = Color.Lerp(floorTint, new Color(1f, 0.95f, 0.72f), 0.65f);
                    wallTint = Color.Lerp(wallTint, new Color(1f, 0.9f, 0.65f), 0.4f);
                    break;
                case RoomType.Shop:
                    floorTint = Color.Lerp(floorTint, new Color(0.8f, 1f, 0.85f), 0.55f);
                    wallTint = Color.Lerp(wallTint, new Color(0.8f, 1f, 0.85f), 0.35f);
                    break;
                case RoomType.Boss:
                    floorTint = Color.Lerp(floorTint, new Color(1f, 0.65f, 0.65f), 0.6f);
                    wallTint = Color.Lerp(wallTint, new Color(1f, 0.6f, 0.6f), 0.45f);
                    break;
            }

            if (floorRenderer != null)
                floorRenderer.color = floorTint;

            if (wallRenderers != null)
            {
                foreach (SpriteRenderer renderer in wallRenderers)
                {
                    if (renderer != null)
                        renderer.color = wallTint;
                }
            }

            if (carpetRenderer != null)
                carpetRenderer.color = Type == RoomType.Treasure
                    ? new Color(0.85f, 0.65f, 0.2f)
                    : new Color(0.55f, 0.12f, 0.18f);
        }

        private void OnDestroy()
        {
            foreach (EnemyHealth health in _aliveEnemies)
            {
                if (health != null)
                    health.OnDied -= HandleEnemyDied;
            }

            _aliveEnemies.Clear();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.25f);
            Gizmos.DrawWireCube(transform.position, roomSize);
        }
    }
}
