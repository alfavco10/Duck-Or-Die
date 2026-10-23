using System;
using UnityEngine;

namespace DuckOrDie.Core
{
    /// <summary>
    /// Estado global de la partida:
    /// vida (en medias corazones), monedas, bombas, llaves y progreso de piso.
    /// La UI se suscribe a los eventos; nadie hace polling.
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        [Header("Vida (1 unidad = medio corazón)")]
        [SerializeField, Min(2)] private int initialMaxHealth = 6; // 3 corazones
        [SerializeField, Min(0)] private int maxHealth = 6;
        [SerializeField, Min(0)] private int currentHealth = 6;

        [Header("Recursos")]
        [SerializeField, Min(0)] private int coins;
        [SerializeField, Min(0)] private int bombs = 2;
        [SerializeField, Min(0)] private int keys = 1;

        [Header("Progreso")]
        [SerializeField, Min(1)] private int floor = 1;
        [SerializeField, Min(1)] private int maxFloors = 5;

        private bool _runWon;
        private float _runStartTime;
        private int _kills;
        private int _roomsCleared;

        public int MaxHealth => maxHealth;
        public int CurrentHealth => currentHealth;
        public int Coins => coins;
        public int Bombs => bombs;
        public int Keys => keys;
        public int Floor => floor;
        public int MaxFloors => maxFloors;
        public int Kills => _kills;
        public int RoomsCleared => _roomsCleared;
        public bool IsDead => currentHealth <= 0;
        public bool RunWon => _runWon;
        public float RunTime => Mathf.Max(0f, Time.time - _runStartTime);

        // ---- Eventos para la UI ----
        public event Action<int, int> OnHealthChanged; // current, max
        public event Action<int> OnDamageTaken;        // medias corazones perdidas
        public event Action<int> OnHealed;             // medias corazones curadas
        public event Action<int> OnCoinsChanged;
        public event Action<int> OnBombsChanged;
        public event Action<int> OnKeysChanged;
        public event Action OnPlayerDied;
        public event Action<int> OnFloorChanged;
        public event Action<int> OnRoomCleared;
        public event Action OnRunWon;
        public event Action OnRunStatsChanged;

        protected override void Awake()
        {
            base.Awake();
            initialMaxHealth = Mathf.Max(2, initialMaxHealth);
            maxHealth = Mathf.Max(2, maxHealth);
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
            _runStartTime = Time.time;
        }

        private void Start()
        {
            RaiseAll();
        }

        // ---------------- VIDA ----------------

        public bool TakeDamage(int halfHearts)
        {
            if (halfHearts <= 0 || currentHealth <= 0 || _runWon)
                return false;

            int applied = Mathf.Min(halfHearts, currentHealth);
            currentHealth -= applied;

            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            OnDamageTaken?.Invoke(applied);

            if (currentHealth <= 0)
                OnPlayerDied?.Invoke();

            return true;
        }

        public int Heal(int halfHearts)
        {
            if (halfHearts <= 0 || currentHealth >= maxHealth)
                return 0;

            int before = currentHealth;
            currentHealth = Mathf.Min(maxHealth, currentHealth + halfHearts);
            int healed = currentHealth - before;

            if (healed > 0)
            {
                OnHealthChanged?.Invoke(currentHealth, maxHealth);
                OnHealed?.Invoke(healed);
            }

            return healed;
        }

        public void AddMaxHealth(int deltaHalfHearts, bool healAdded = true)
        {
            if (deltaHalfHearts == 0)
                return;

            maxHealth = Mathf.Max(2, maxHealth + deltaHalfHearts);

            if (healAdded && deltaHalfHearts > 0)
                currentHealth += deltaHalfHearts;

            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void SetMaxHealth(int newMax, bool keepRatio = false)
        {
            float ratio = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
            maxHealth = Mathf.Max(2, newMax);
            currentHealth = keepRatio
                ? Mathf.RoundToInt(maxHealth * ratio)
                : Mathf.Min(currentHealth, maxHealth);

            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        // ---------------- RECURSOS ----------------

        public void AddCoins(int amount)
        {
            if (amount == 0) return;
            coins = Mathf.Max(0, coins + amount);
            OnCoinsChanged?.Invoke(coins);
        }

        public bool SpendCoins(int amount)
        {
            if (amount <= 0) return true;
            if (coins < amount) return false;

            coins -= amount;
            OnCoinsChanged?.Invoke(coins);
            return true;
        }

        public void AddBombs(int amount)
        {
            if (amount == 0) return;
            bombs = Mathf.Max(0, bombs + amount);
            OnBombsChanged?.Invoke(bombs);
        }

        public bool SpendBomb()
        {
            if (bombs <= 0) return false;

            bombs--;
            OnBombsChanged?.Invoke(bombs);
            return true;
        }

        public void AddKeys(int amount)
        {
            if (amount == 0) return;
            keys = Mathf.Max(0, keys + amount);
            OnKeysChanged?.Invoke(keys);
        }

        public bool SpendKey()
        {
            if (keys <= 0) return false;

            keys--;
            OnKeysChanged?.Invoke(keys);
            return true;
        }

        // ---------------- PROGRESO ----------------

        public void SetFloor(int newFloor)
        {
            floor = Mathf.Max(1, newFloor);
            OnFloorChanged?.Invoke(floor);
            OnRunStatsChanged?.Invoke();
        }

        public void RegisterKill()
        {
            _kills++;
            OnRunStatsChanged?.Invoke();
        }

        public void RegisterRoomClear()
        {
            _roomsCleared++;
            OnRoomCleared?.Invoke(_roomsCleared);
            OnRunStatsChanged?.Invoke();
        }

        public void WinRun()
        {
            if (_runWon)
                return;

            _runWon = true;
            OnRunWon?.Invoke();
        }

        // ---------------- RUN ----------------

        public void ResetRun()
        {
            initialMaxHealth = Mathf.Max(2, initialMaxHealth);
            maxHealth = initialMaxHealth;
            currentHealth = maxHealth;
            coins = 0;
            bombs = 2;
            keys = 1;
            floor = 1;
            _kills = 0;
            _roomsCleared = 0;
            _runWon = false;
            _runStartTime = Time.time;
            RaiseAll();
            OnFloorChanged?.Invoke(floor);
            OnRunStatsChanged?.Invoke();
        }

        private void RaiseAll()
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            OnCoinsChanged?.Invoke(coins);
            OnBombsChanged?.Invoke(bombs);
            OnKeysChanged?.Invoke(keys);
            OnFloorChanged?.Invoke(floor);
            OnRunStatsChanged?.Invoke();
        }
    }
}
