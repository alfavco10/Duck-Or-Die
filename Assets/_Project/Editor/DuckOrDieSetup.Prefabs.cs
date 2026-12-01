#if UNITY_EDITOR
using DuckOrDie.Combat;
using DuckOrDie.Core;
using DuckOrDie.Dungeon;
using DuckOrDie.Enemies;
using DuckOrDie.Items;
using DuckOrDie.Player;
using DuckOrDie.UI;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace DuckOrDie.EditorTools
{
    public static partial class DuckOrDieSetup
    {
        private static void CreatePrefabs()
        {
            EnsureFolder(PrefabDir);
            EnsureFolder(PrefabDir + "/Player");
            EnsureFolder(PrefabDir + "/Combat");
            EnsureFolder(PrefabDir + "/Enemies");
            EnsureFolder(PrefabDir + "/Items");
            EnsureFolder(PrefabDir + "/Items/Pickups");
            EnsureFolder(PrefabDir + "/UI");
            EnsureFolder(PrefabDir + "/Dungeon");
            EnsureFolder(PrefabDir + "/Core");

            CreateAudioAssets();
            CreateBatPrefab();
            CreateExplosionPrefabs();
            CreateTearPrefab();
            CreateEnemyTearPrefab();
            CreatePickupPrefabs();
            CreateFloatingTextPrefab();
            CreateEnemyPrefabs();
            CreateBossPrefabs();
            CreateDoorPrefab();
            CreateSealedDoorPrefab();
            CreateHatchPrefab();
            CreateBombPrefab();
            CreateItemPedestalPrefab();
            CreateShopItemPrefab();
            CreateBreakablePrefabs();
            CreateTorchPrefab();
            CreatePlayerPrefab();
            CreateAudioManagerPrefab();
            CreateRoomPrefabs();

            Debug.Log("[DuckOrDieSetup] Prefabs generados.");
        }

        // ---------------- COMBATE ----------------

        private static void CreateBatPrefab()
        {
            GameObject go = new GameObject("BatSwing");
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = _bat;
            renderer.sortingOrder = 12;

            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            _batPrefab = SavePrefab(go, PrefabDir + "/Combat/BatSwing.prefab");
        }

        private static void CreateExplosionPrefabs()
        {
            GameObject explosion = new GameObject("Explosion");
            SpriteRenderer explosionRenderer = explosion.AddComponent<SpriteRenderer>();
            explosionRenderer.sprite = _explosion;
            explosionRenderer.sortingOrder = 20;
            if (_spriteMaterial != null)
                explosionRenderer.sharedMaterial = _spriteMaterial;
            explosion.transform.localScale = Vector3.one * 1.5f;

            AutoDestroy explosionAuto = explosion.AddComponent<AutoDestroy>();
            SetFloat(explosionAuto, "lifetime", 0.38f);
            SetFloat(explosionAuto, "endScale", 1.8f);
            _explosionPrefab = SavePrefab(explosion, PrefabDir + "/Combat/Explosion.prefab");

            GameObject hit = new GameObject("HitEffect");
            SpriteRenderer hitRenderer = hit.AddComponent<SpriteRenderer>();
            hitRenderer.sprite = _explosion;
            hitRenderer.sortingOrder = 19;
            if (_spriteMaterial != null)
                hitRenderer.sharedMaterial = _spriteMaterial;
            hit.transform.localScale = Vector3.one * 0.4f;

            AutoDestroy hitAuto = hit.AddComponent<AutoDestroy>();
            SetFloat(hitAuto, "lifetime", 0.2f);
            SetFloat(hitAuto, "endScale", 1.6f);
            _hitEffectPrefab = SavePrefab(hit, PrefabDir + "/Combat/HitEffect.prefab");
        }

        private static void CreateTearPrefab()
        {
            GameObject tear = new GameObject("Tear");
            tear.layer = PlayerProjectileLayer;

            SpriteRenderer renderer = tear.AddComponent<SpriteRenderer>();
            renderer.sprite = _tear;
            renderer.sortingOrder = 8;
            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            Rigidbody2D rb = tear.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D collider = tear.AddComponent<CircleCollider2D>();
            collider.radius = 0.18f;
            collider.isTrigger = true;

            Projectile projectile = tear.AddComponent<Projectile>();
            SetInt(projectile, "hitMask", 1 << EnemyLayer);
            SetInt(projectile, "obstacleMask", (1 << ObstacleLayer) | (1 << DoorLayer));
            SetObject(projectile, "hitEffectPrefab", _hitEffectPrefab);

            _tearPrefab = SavePrefab(tear, PrefabDir + "/Combat/Tear.prefab");
        }

        private static void CreateEnemyTearPrefab()
        {
            GameObject tear = new GameObject("EnemyTear");
            tear.layer = EnemyProjectileLayer;

            SpriteRenderer renderer = tear.AddComponent<SpriteRenderer>();
            renderer.sprite = _enemyTear;
            renderer.sortingOrder = 7;
            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            Rigidbody2D rb = tear.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D collider = tear.AddComponent<CircleCollider2D>();
            collider.radius = 0.16f;
            collider.isTrigger = true;

            Projectile projectile = tear.AddComponent<Projectile>();
            SetInt(projectile, "hitMask", 1 << PlayerLayer);
            SetInt(projectile, "obstacleMask", (1 << ObstacleLayer) | (1 << DoorLayer));
            SetObject(projectile, "hitEffectPrefab", _hitEffectPrefab);

            _enemyTearPrefab = SavePrefab(tear, PrefabDir + "/Combat/EnemyTear.prefab");
        }

        // ---------------- ENEMIGOS ----------------

        private static void CreateEnemyPrefabs()
        {
            _enemyPrefabs = new GameObject[14];

            _enemyPrefabs[0] = CreateEnemyVariant(
                "Gaper", _enemyGaper, EnemyPattern.Chaser, 8, 2.6f, 1, 0.9f, 1f);

            _enemyFlyPrefab = CreateEnemyVariant(
                "Fly", _enemyFly, EnemyPattern.Erratic, 5, 4.2f, 1, 0.4f, 0.82f);
            _enemyPrefabs[1] = _enemyFlyPrefab;

            _enemyPrefabs[2] = CreateEnemyVariant(
                "Pooter", _enemyPooter, EnemyPattern.Shooter, 9, 1.5f, 1, 1.4f, 1f,
                preferredRange: 4.5f, fireInterval: 2.4f, volleyCount: 1,
                projectileSpeed: 4.6f);

            _enemyPrefabs[3] = CreateEnemyVariant(
                "Horf", _enemyHorf, EnemyPattern.Shooter, 12, 0f, 1, 1f, 1.05f,
                preferredRange: 5f, fireInterval: 2.1f, volleyCount: 3,
                spreadAngle: 13f, projectileSpeed: 4.8f);

            _enemyPrefabs[4] = CreateEnemyVariant(
                "Clotty", _enemyClotty, EnemyPattern.Radial, 14, 0.9f, 2, 1.5f, 1.05f,
                preferredRange: 4f, fireInterval: 2.7f, radialCount: 4,
                projectileSpeed: 4f, contactDamage: 1);

            _enemyPrefabs[5] = CreateEnemyVariant(
                "Hopper", _enemyHopper, EnemyPattern.Hopper, 10, 2.8f, 2, 0.6f, 1f);

            _enemyPrefabs[6] = CreateEnemyVariant(
                "Charger", _enemyCharger, EnemyPattern.Charger, 16, 2f, 2, 1f, 1.1f,
                contactDamage: 1);

            _enemyPrefabs[7] = CreateEnemyVariant(
                "Spinner", _enemySpinner, EnemyPattern.Radial, 12, 1.1f, 2, 1.6f, 1f,
                preferredRange: 3.6f, fireInterval: 2.5f, radialCount: 8,
                projectileSpeed: 3.8f);

            _enemyPrefabs[8] = CreateEnemyVariant(
                "Mulligan", _enemyMulligan, EnemyPattern.Splitter, 14, 1.4f, 2, 1f, 1.15f,
                minionPrefab: _enemyFlyPrefab, minionCount: 2);

            _enemyPrefabs[9] = CreateEnemyVariant(
                "Boomer", _enemyBoomer, EnemyPattern.Exploder, 8, 2.4f, 2, 1f, 1f,
                contactDamage: 1);

            _enemyPrefabs[10] = CreateEnemyVariant(
                "Knight", _enemyKnight, EnemyPattern.Charger, 22, 1.8f, 3, 1f, 1.15f,
                contactDamage: 2);

            _enemyPrefabs[11] = CreateEnemyVariant(
                "Ghost", _enemyGhost, EnemyPattern.Ghost, 12, 1.7f, 3, 0.8f, 1.05f,
                contactDamage: 1);

            _enemyPrefabs[12] = CreateEnemyVariant(
                "Turret", _enemyTurret, EnemyPattern.Turret, 16, 0f, 3, 1f, 1.1f,
                fireInterval: 1.8f, radialCount: 8, projectileSpeed: 4.2f);

            _enemyPrefabs[13] = CreateEnemyVariant(
                "Host", _enemyHost, EnemyPattern.Peek, 18, 0f, 4, 1f, 1.15f,
                fireInterval: 2.4f, volleyCount: 3, spreadAngle: 14f,
                projectileSpeed: 5f);

            _enemyPrefab = _enemyPrefabs[0];
        }

        private static GameObject CreateEnemyVariant(
            string name,
            Sprite sprite,
            EnemyPattern pattern,
            int health,
            float moveSpeed,
            int minFloor,
            float stopDistance,
            float visualScale,
            float preferredRange = 4.5f,
            float fireInterval = 2.2f,
            int volleyCount = 1,
            float spreadAngle = 0f,
            int radialCount = 8,
            float projectileSpeed = 4.5f,
            int contactDamage = 1,
            GameObject minionPrefab = null,
            int minionCount = 2)
        {
            GameObject root = new GameObject(name);
            root.layer = EnemyLayer;

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D collider = root.AddComponent<CircleCollider2D>();
            collider.radius = 0.33f * visualScale;

            GameObject pivot = new GameObject("VisualPivot");
            pivot.transform.SetParent(root.transform, false);

            SpriteRenderer shadow = AddSprite(
                root.transform, "Shadow", _shadow, 3, new Vector3(0f, -0.34f, 0f),
                new Vector3(0.8f, 0.55f, 1f));
            shadow.color = new Color(1f, 1f, 1f, 0.55f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(pivot.transform, false);
            visual.transform.localScale = Vector3.one * visualScale;

            SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 8;
            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            IdleAnimator idle = visual.AddComponent<IdleAnimator>();
            SetFloat(idle, "bobHeight", 0.035f);
            SetFloat(idle, "bobSpeed", 2.2f);

            EnemyHealth healthComponent = root.AddComponent<EnemyHealth>();
            SetInt(healthComponent, "maxHealth", health);
            SetObject(healthComponent, "spriteRenderer", renderer);
            SetObject(healthComponent, "deathEffectPrefab", _hitEffectPrefab);

            EnemyBrain brain = root.AddComponent<EnemyBrain>();
            SetEnum(brain, "pattern", (int)pattern);
            SetInt(brain, "minFloor", minFloor);
            SetFloat(brain, "moveSpeed", moveSpeed);
            SetFloat(brain, "stopDistance", stopDistance);
            SetFloat(brain, "preferredRange", preferredRange);
            SetFloat(brain, "fireInterval", fireInterval);
            SetInt(brain, "volleyCount", volleyCount);
            SetFloat(brain, "spreadAngle", spreadAngle);
            SetInt(brain, "radialCount", radialCount);
            SetFloat(brain, "projectileSpeed", projectileSpeed);
            SetInt(brain, "projectileDamage", 1);
            SetFloat(brain, "firstShotDelay", 0.7f);
            SetFloat(brain, "windupTime", 0.18f);
            SetObject(brain, "projectilePrefab", _enemyTearPrefab);
            SetInt(brain, "playerMask", 1 << PlayerLayer);
            SetObject(brain, "explosionEffectPrefab", _explosionPrefab);
            SetFloat(brain, "explodeRadius", 2.2f);
            SetInt(brain, "explodeDamage", 2);
            SetFloat(brain, "fuseTime", 0.7f);
            SetObject(brain, "visualPivot", pivot.transform);
            SetObject(brain, "spriteRenderer", renderer);

            if (minionPrefab != null)
            {
                SetObject(brain, "minionPrefab", minionPrefab);
                SetInt(brain, "minionCount", minionCount);
            }

            EnemyContactDamage contact = root.AddComponent<EnemyContactDamage>();
            SetInt(contact, "damage", contactDamage);
            SetFloat(contact, "knockbackForce", 6f);
            SetFloat(contact, "cooldown", 0.85f);

            string path = PrefabDir + "/Enemies/" + name + ".prefab";
            GameObject prefab = SavePrefab(root, path);
            CharacterArtGenerator.ApplyToEnemyPrefab(path, CharacterArtGenerator.GetSpec(name));
            return prefab;
        }

        private static void CreateBossPrefabs()
        {
            _bossPrefabs = new GameObject[4];

            _bossPrefabs[0] = CreateBossVariant(
                "BossMonstro", _bossMonstro, BossKind.Monstro, "MONSTRO",
                120, 1.8f, 4f, 3.2f, 2.2f, 10, 5, 16, null, 0);

            _bossPrefabs[1] = CreateBossVariant(
                "BossDuke", _bossDuke, BossKind.Duke, "EL DUQUE",
                150, 1.5f, 4.2f, 3.4f, 2.6f, 10, 5, 14, _enemyFlyPrefab, 2);

            _bossPrefabs[2] = CreateBossVariant(
                "BossLarry", _bossLarry, BossKind.Larry, "LARRY JR.",
                180, 2f, 4.5f, 3f, 2.4f, 8, 4, 15, null, 0);

            _bossPrefabs[3] = CreateBossVariant(
                "BossGemini", _bossGemini, BossKind.Gemini, "GÉMINIS",
                210, 1.9f, 3.2f, 2.8f, 2f, 12, 5, 16, _enemyFlyPrefab, 2);

            _bossPrefab = _bossPrefabs[0];
        }

        private static GameObject CreateBossVariant(
            string name,
            Sprite sprite,
            BossKind kind,
            string displayName,
            int health,
            float moveSpeed,
            float preferredRange,
            float attackInterval,
            float secondaryInterval,
            int radialCount,
            int spreadCount,
            float spreadAngle,
            GameObject minionPrefab,
            int minionCount)
        {
            GameObject root = new GameObject(name);
            root.layer = EnemyLayer;

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D collider = root.AddComponent<CircleCollider2D>();
            collider.radius = 0.78f;

            GameObject pivot = new GameObject("VisualPivot");
            pivot.transform.SetParent(root.transform, false);

            SpriteRenderer shadow = AddSprite(
                root.transform, "Shadow", _shadow, 3, new Vector3(0f, -0.72f, 0f),
                new Vector3(1.9f, 1.1f, 1f));
            shadow.color = new Color(1f, 1f, 1f, 0.6f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(pivot.transform, false);

            SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 9;
            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            IdleAnimator idle = visual.AddComponent<IdleAnimator>();
            SetFloat(idle, "bobHeight", 0.03f);
            SetFloat(idle, "bobSpeed", 1.8f);
            SetFloat(idle, "pulseAmount", 0.012f);

            EnemyHealth healthComponent = root.AddComponent<EnemyHealth>();
            SetInt(healthComponent, "maxHealth", health);
            SetBool(healthComponent, "isBoss", true);
            SetObject(healthComponent, "spriteRenderer", renderer);
            SetString(healthComponent, "displayName", displayName);
            SetObject(healthComponent, "deathEffectPrefab", _explosionPrefab);

            BossBrain brain = root.AddComponent<BossBrain>();
            SetEnum(brain, "kind", (int)kind);
            SetFloat(brain, "moveSpeed", moveSpeed);
            SetFloat(brain, "preferredRange", preferredRange);
            SetFloat(brain, "attackInterval", attackInterval);
            SetFloat(brain, "secondaryInterval", secondaryInterval);
            SetObject(brain, "projectilePrefab", _enemyTearPrefab);
            SetFloat(brain, "projectileSpeed", 5.2f);
            SetInt(brain, "projectileDamage", 1);
            SetInt(brain, "radialCount", radialCount);
            SetInt(brain, "spreadCount", spreadCount);
            SetFloat(brain, "spreadAngle", spreadAngle);
            SetObject(brain, "visualPivot", pivot.transform);
            SetObject(brain, "spriteRenderer", renderer);
            SetObject(brain, "slamEffectPrefab", _explosionPrefab);

            if (minionPrefab != null)
            {
                SetObject(brain, "minionPrefab", minionPrefab);
                SetInt(brain, "minionCount", minionCount);
            }

            EnemyContactDamage contact = root.AddComponent<EnemyContactDamage>();
            SetInt(contact, "damage", 2);
            SetFloat(contact, "knockbackForce", 9f);
            SetFloat(contact, "cooldown", 0.9f);

            string path = PrefabDir + "/Enemies/" + name + ".prefab";
            GameObject prefab = SavePrefab(root, path);
            CharacterArtGenerator.ApplyToEnemyPrefab(path, CharacterArtGenerator.GetSpec(name));
            return prefab;
        }

        // ---------------- PUERTAS, TRAMPILLA, BOMBAS ----------------

        private static void CreateDoorPrefab()
        {
            GameObject door = new GameObject("Door");
            door.layer = DoorLayer;

            SpriteRenderer renderer = door.AddComponent<SpriteRenderer>();
            renderer.sprite = _door;
            renderer.sortingOrder = 2;
            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            BoxCollider2D collider = door.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(1.5f, 2.2f);

            Door doorComponent = door.AddComponent<Door>();
            SetFloat(doorComponent, "spawnOffset", 2f);
            SetObject(doorComponent, "spriteRenderer", renderer);
            SetObject(doorComponent, "openSprite", _doorOpen);
            SetObject(doorComponent, "closedSprite", _door);
            SetObject(doorComponent, "lockedSprite", _doorLocked);

            GameObject textAnchor = new GameObject("FloatingTextAnchor");
            textAnchor.transform.SetParent(door.transform, false);
            textAnchor.transform.localPosition = new Vector3(0f, 1.5f, 0f);

            if (_floatingTextPrefab != null)
                SetObject(doorComponent, "floatingTextPrefab", _floatingTextPrefab);

            SetObject(doorComponent, "floatingTextAnchor", textAnchor.transform);

            _doorPrefab = SavePrefab(door, PrefabDir + "/Dungeon/Door.prefab");
        }

        private static void CreateSealedDoorPrefab()
        {
            GameObject door = new GameObject("SealedDoor");
            door.layer = ObstacleLayer;

            SpriteRenderer renderer = door.AddComponent<SpriteRenderer>();
            renderer.sprite = _sealedDoor;
            renderer.sortingOrder = 3;
            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            BoxCollider2D collider = door.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(1.6f, 2.3f);

            _sealedDoorPrefab = SavePrefab(door, PrefabDir + "/Dungeon/SealedDoor.prefab");
        }

        private static void CreateHatchPrefab()
        {
            GameObject hatch = new GameObject("FloorHatch");
            hatch.layer = PickupLayer;

            SpriteRenderer hatchRenderer = hatch.AddComponent<SpriteRenderer>();
            hatchRenderer.sprite = _hatch;
            hatchRenderer.sortingOrder = 4;
            if (_spriteMaterial != null)
                hatchRenderer.sharedMaterial = _spriteMaterial;

            SpriteRenderer glow = AddSprite(
                hatch.transform, "Glow", _glow, 2, new Vector3(0f, 0.1f, 0f),
                new Vector3(2.4f, 2.4f, 1f));
            glow.color = new Color(0.55f, 1f, 0.7f, 0.25f);

            SpriteRenderer beam = AddSprite(
                hatch.transform, "Beam", _beam, 6, new Vector3(0f, 1.75f, 0f),
                new Vector3(1.6f, 3.6f, 1f));
            beam.color = new Color(0.55f, 1f, 0.8f, 0.22f);

            BoxCollider2D collider = hatch.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(1.5f, 1.5f);
            collider.isTrigger = true;

            FloorHatch hatchComponent = hatch.AddComponent<FloorHatch>();
            SetObject(hatchComponent, "hatchRenderer", hatchRenderer);
            SetObject(hatchComponent, "glowRenderer", glow);
            SetObject(hatchComponent, "beamRenderer", beam);

            TextMeshPro prompt = CreateWorldText(
                hatch.transform, "Prompt", "SIGUIENTE PISO",
                new Vector3(0f, 1.35f, 0f), new Vector2(4f, 0.8f),
                6f, new Color(0.75f, 1f, 0.85f), 51);

            if (prompt != null)
                SetObject(hatchComponent, "promptLabel", prompt);

            _hatchPrefab = SavePrefab(hatch, PrefabDir + "/Dungeon/FloorHatch.prefab");
        }

        private static void CreateBombPrefab()
        {
            GameObject bomb = new GameObject("Bomb");
            bomb.layer = PlayerProjectileLayer;

            SpriteRenderer renderer = bomb.AddComponent<SpriteRenderer>();
            renderer.sprite = _bomb;
            renderer.sortingOrder = 6;
            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            AddSprite(
                bomb.transform, "Shadow", _shadow, 3, new Vector3(0f, -0.32f, 0f),
                new Vector3(0.7f, 0.4f, 1f)).color = new Color(1f, 1f, 1f, 0.55f);

            Bomb bombComponent = bomb.AddComponent<Bomb>();
            SetFloat(bombComponent, "fuseTime", 1.6f);
            SetFloat(bombComponent, "explosionRadius", 2.3f);
            SetInt(bombComponent, "damage", 4);
            SetFloat(bombComponent, "knockbackForce", 10f);
            SetInt(bombComponent, "damageMask", (1 << PlayerLayer) | (1 << EnemyLayer) | (1 << ObstacleLayer));
            SetObject(bombComponent, "explosionEffectPrefab", _explosionPrefab);
            SetObject(bombComponent, "spriteRenderer", renderer);

            _bombPrefab = SavePrefab(bomb, PrefabDir + "/Combat/Bomb.prefab");
        }

        // ---------------- PICKUPS ----------------

        private static GameObject CreatePickupPrefab(string name, Sprite sprite, PickupType type, int amount)
        {
            GameObject pickup = new GameObject(name);
            pickup.layer = PickupLayer;

            SpriteRenderer renderer = pickup.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 5;
            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            CircleCollider2D collider = pickup.AddComponent<CircleCollider2D>();
            collider.radius = 0.3f;
            collider.isTrigger = true;

            Pickup pickupComponent = pickup.AddComponent<Pickup>();
            SetEnum(pickupComponent, "type", (int)type);
            SetInt(pickupComponent, "amount", amount);
            SetFloat(pickupComponent, "magnetRadius", 1.8f);
            SetFloat(pickupComponent, "magnetSpeed", 7f);

            return SavePrefab(pickup, PrefabDir + "/Items/Pickups/" + name + ".prefab");
        }

        private static void CreatePickupPrefabs()
        {
            EnsureFolder(PrefabDir + "/Items/Pickups");

            _halfHeartPrefab = CreatePickupPrefab("HalfHeart", _heartHalf, PickupType.HalfHeart, 1);
            _fullHeartPrefab = CreatePickupPrefab("FullHeart", _heartFull, PickupType.FullHeart, 2);
            _coinPrefab = CreatePickupPrefab("Coin", _coin, PickupType.Coin, 1);
            _bombPickupPrefab = CreatePickupPrefab("BombPickup", _bomb, PickupType.Bomb, 1);
            _keyPickupPrefab = CreatePickupPrefab("Key", _key, PickupType.Key, 1);
        }

        // ---------------- TEXTO FLOTANTE ----------------

        private static void CreateFloatingTextPrefab()
        {
            if (_font == null)
            {
                Debug.LogWarning("[DuckOrDieSetup] Sin fuente TMP: no se creará el prefab de texto flotante.");
                return;
            }

            GameObject textObject = new GameObject("FloatingText");
            TextMeshPro text = textObject.AddComponent<TextMeshPro>();
            text.font = _font;
            text.fontSize = 4f;
            text.alignment = TextAlignmentOptions.Center;
            text.text = "+1";
            text.color = Color.white;
            text.rectTransform.sizeDelta = new Vector2(10f, 3f);

            if (text.fontSharedMaterial == null && _font.material != null)
                text.fontSharedMaterial = _font.material;

            MeshRenderer meshRenderer = textObject.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
                meshRenderer.sortingOrder = 50;

            textObject.transform.localScale = Vector3.one * 0.28f;

            FloatingText floatingText = textObject.AddComponent<FloatingText>();
            SetObject(floatingText, "label", text);

            _floatingTextPrefab = SavePrefab(textObject, PrefabDir + "/UI/FloatingText.prefab");
        }

        private static TextMeshPro CreateWorldText(
            Transform parent,
            string name,
            string content,
            Vector3 localPosition,
            Vector2 size,
            float fontSize,
            Color color,
            int sortingOrder)
        {
            if (_font == null)
                return null;

            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            textObject.transform.localPosition = localPosition;

            TextMeshPro text = textObject.AddComponent<TextMeshPro>();
            text.font = _font;
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.text = content;
            text.color = color;
            text.rectTransform.sizeDelta = size;

            if (text.fontSharedMaterial == null && _font.material != null)
                text.fontSharedMaterial = _font.material;

            MeshRenderer meshRenderer = textObject.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
                meshRenderer.sortingOrder = sortingOrder;

            textObject.transform.localScale = Vector3.one * 0.24f;
            return text;
        }

        // ---------------- PEDESTALES Y TIENDA ----------------

        private static void CreateItemPedestalPrefab()
        {
            GameObject pedestalObject = new GameObject("ItemPedestal");
            pedestalObject.layer = PickupLayer;

            BoxCollider2D collider = pedestalObject.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(1.1f, 1.4f);
            collider.offset = new Vector2(0f, 0.3f);

            ItemPedestal pedestal = pedestalObject.AddComponent<ItemPedestal>();

            AddSprite(
                pedestalObject.transform, "Shadow", _shadow, 2, new Vector3(0f, -0.2f, 0f),
                new Vector3(1.2f, 0.6f, 1f)).color = new Color(1f, 1f, 1f, 0.5f);

            AddSprite(pedestalObject.transform, "Base", _pedestal, 4, Vector3.zero);

            SpriteRenderer glow = AddSprite(
                pedestalObject.transform, "Glow", _glow, 3, new Vector3(0f, 0.7f, 0f),
                new Vector3(1.4f, 1.4f, 1f));
            glow.color = new Color(1f, 0.8f, 0.3f, 0.3f);

            SpriteRenderer itemRenderer = AddSprite(
                pedestalObject.transform,
                "ItemVisual",
                null,
                6,
                new Vector3(0f, 0.75f, 0f),
                Vector3.one * 1.35f);

            GameObject textAnchor = new GameObject("FloatingTextAnchor");
            textAnchor.transform.SetParent(pedestalObject.transform, false);
            textAnchor.transform.localPosition = new Vector3(0f, 1.8f, 0f);

            SetObject(pedestal, "itemRenderer", itemRenderer);
            SetObject(pedestal, "itemVisual", itemRenderer.transform);
            SetObject(pedestal, "glowRenderer", glow);

            if (_floatingTextPrefab != null)
                SetObject(pedestal, "floatingTextPrefab", _floatingTextPrefab);

            SetObject(pedestal, "floatingTextAnchor", textAnchor.transform);

            _pedestalPrefab = SavePrefab(pedestalObject, PrefabDir + "/Items/ItemPedestal.prefab");
        }

        private static void CreateShopItemPrefab()
        {
            GameObject root = new GameObject("ShopItem");
            root.layer = PickupLayer;

            BoxCollider2D collider = root.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(1.2f, 1.6f);
            collider.offset = new Vector2(0f, 0.35f);

            ShopItem shopItem = root.AddComponent<ShopItem>();

            AddSprite(
                root.transform, "Shadow", _shadow, 2, new Vector3(0f, -0.2f, 0f),
                new Vector3(1.2f, 0.6f, 1f)).color = new Color(1f, 1f, 1f, 0.5f);

            AddSprite(root.transform, "Base", _pedestal, 4, Vector3.zero);

            SpriteRenderer glow = AddSprite(
                root.transform, "Glow", _glow, 3, new Vector3(0f, 0.75f, 0f),
                new Vector3(1.5f, 1.5f, 1f));
            glow.color = new Color(0.45f, 1f, 0.55f, 0.28f);

            SpriteRenderer itemRenderer = AddSprite(
                root.transform, "ItemVisual", null, 6,
                new Vector3(0f, 0.8f, 0f), Vector3.one * 1.25f);

            TextMeshPro price = CreateWorldText(
                root.transform, "Price", "15 $", new Vector3(0f, 1.55f, 0f),
                new Vector2(4f, 0.7f), 6f, new Color(1f, 0.85f, 0.35f), 51);

            GameObject textAnchor = new GameObject("FloatingTextAnchor");
            textAnchor.transform.SetParent(root.transform, false);
            textAnchor.transform.localPosition = new Vector3(0f, 2f, 0f);

            SetObject(shopItem, "itemRenderer", itemRenderer);
            SetObject(shopItem, "itemVisual", itemRenderer.transform);
            SetObject(shopItem, "glowRenderer", glow);

            if (price != null)
                SetObject(shopItem, "priceLabel", price);

            if (_floatingTextPrefab != null)
                SetObject(shopItem, "floatingTextPrefab", _floatingTextPrefab);

            SetObject(shopItem, "floatingTextAnchor", textAnchor.transform);

            _shopItemPrefab = SavePrefab(root, PrefabDir + "/Items/ShopItem.prefab");
        }

        // ---------------- DESTRUCTIBLES Y ANTORCHAS ----------------

        private static void CreateBreakablePrefabs()
        {
            _rockPrefab = CreateBreakablePrefab(
                "Rock", _rock, 2, 0.55f,
                new[] { _coinPrefab, _halfHeartPrefab, _bombPickupPrefab });

            _poopPrefab = CreateBreakablePrefab(
                "Poop", _poop, 1, 0.65f,
                new[] { _coinPrefab, _halfHeartPrefab, _keyPickupPrefab });
        }

        private static GameObject CreateBreakablePrefab(
            string name, Sprite sprite, int health, float dropChance, GameObject[] drops)
        {
            GameObject root = new GameObject(name);
            root.layer = ObstacleLayer;

            AddSprite(
                root.transform, "Shadow", _shadow, 2, new Vector3(0f, -0.25f, 0f),
                new Vector3(0.85f, 0.5f, 1f)).color = new Color(1f, 1f, 1f, 0.5f);

            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 5;
            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            BoxCollider2D collider = root.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(0.8f, 0.8f);

            Breakable breakable = root.AddComponent<Breakable>();
            SetInt(breakable, "maxHealth", health);
            SetObject(breakable, "spriteRenderer", renderer);
            SetObject(breakable, "breakEffectPrefab", _hitEffectPrefab);
            SetFloat(breakable, "dropChance", dropChance);
            SetArray(breakable, "dropPrefabs", drops);

            return SavePrefab(root, PrefabDir + "/Dungeon/" + name + ".prefab");
        }

        private static void CreateTorchPrefab()
        {
            GameObject root = new GameObject("Torch");

            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = _torch;
            renderer.sortingOrder = 4;
            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            SpriteRenderer glow = AddSprite(
                root.transform, "Glow", _glow, 2, new Vector3(0f, 0.45f, 0f),
                new Vector3(1.8f, 1.8f, 1f));
            glow.color = new Color(1f, 0.55f, 0.18f, 0.3f);

            SpriteRenderer flame = AddSprite(
                root.transform, "Flame", _flame, 6, new Vector3(0f, 0.62f, 0f),
                new Vector3(0.8f, 1f, 1f));
            flame.color = new Color(1f, 0.75f, 0.35f, 0.95f);

            TorchFlicker flicker = root.AddComponent<TorchFlicker>();
            SetObject(flicker, "flame", flame.transform);
            SetObject(flicker, "glow", glow);

            _torchPrefab = SavePrefab(root, PrefabDir + "/Dungeon/Torch.prefab");
        }

        // ---------------- JUGADOR ----------------

        private static void CreatePlayerPrefab()
        {
            GameObject player = new GameObject("Player");
            player.layer = PlayerLayer;

            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CapsuleCollider2D collider = player.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.65f, 0.95f);

            AddSprite(
                player.transform, "Shadow", _shadow, 3, new Vector3(0f, -0.44f, 0f),
                new Vector3(1.1f, 0.65f, 1f)).color = new Color(1f, 1f, 1f, 0.6f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(player.transform, false);

            SpriteRenderer visualRenderer = visual.AddComponent<SpriteRenderer>();
            visualRenderer.sprite = _duck;
            visualRenderer.sortingOrder = 10;
            if (_spriteMaterial != null)
                visualRenderer.sharedMaterial = _spriteMaterial;

            PlayerInputHandler input = player.AddComponent<PlayerInputHandler>();

            PlayerController controller = player.AddComponent<PlayerController>();
            SetObject(controller, "spriteRenderer", visualRenderer);

            player.AddComponent<PlayerStats>();

            PlayerVisualAnimator visualAnimator = visual.AddComponent<PlayerVisualAnimator>();
            SetObject(visualAnimator, "visual", visual.transform);
            SetObject(visualAnimator, "spriteRenderer", visualRenderer);
            SetObject(visualAnimator, "body", rb);

            // Si la hoja animada del pato ya existe, conecta Animator, clips y driver.
            DuckSpriteGenerator.ApplyToPlayer(player, visual, visualRenderer);

            GameObject firePoint = new GameObject("FirePoint");
            firePoint.transform.SetParent(player.transform, false);
            firePoint.transform.localPosition = new Vector3(0.5f, 0f, 0f);

            GameObject meleePivot = new GameObject("MeleePivot");
            meleePivot.transform.SetParent(player.transform, false);

            GameObject batAnchor = new GameObject("BatAnchor");
            batAnchor.transform.SetParent(meleePivot.transform, false);
            batAnchor.transform.localPosition = new Vector3(0.65f, 0f, 0f);

            MeleeWeapon melee = meleePivot.AddComponent<MeleeWeapon>();
            SetInt(melee, "hitMask", (1 << EnemyLayer) | (1 << ObstacleLayer));
            SetObject(melee, "pivot", meleePivot.transform);
            SetObject(melee, "swingAnchor", batAnchor.transform);
            SetObject(melee, "swingVisualPrefab", _batPrefab);

            PlayerShooter shooter = player.AddComponent<PlayerShooter>();
            SetObject(shooter, "input", input);
            SetObject(shooter, "firePoint", firePoint.transform);
            SetObject(shooter, "projectilePrefab", _tearPrefab);
            SetObject(shooter, "meleeWeapon", melee);
            SetObject(shooter, "visualRoot", visual.transform);

            GameObject bombDrop = new GameObject("BombDropPoint");
            bombDrop.transform.SetParent(player.transform, false);
            bombDrop.transform.localPosition = new Vector3(0f, -0.4f, 0f);

            PlayerBombController bombController = player.AddComponent<PlayerBombController>();
            SetObject(bombController, "input", input);
            SetObject(bombController, "bombPrefab", _bombPrefab);
            SetObject(bombController, "dropPoint", bombDrop.transform);

            PlayerActiveItem active = player.AddComponent<PlayerActiveItem>();
            SetObject(active, "input", input);
            SetObject(active, "controller", controller);
            SetObject(active, "bombPrefab", _bombPrefab);

            _playerPrefab = SavePrefab(player, PrefabDir + "/Player/Player.prefab");
        }
    }
}
#endif
