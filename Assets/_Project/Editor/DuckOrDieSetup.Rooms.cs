#if UNITY_EDITOR
using DuckOrDie.Dungeon;
using DuckOrDie.Items;
using UnityEditor;
using UnityEngine;

namespace DuckOrDie.EditorTools
{
    public static partial class DuckOrDieSetup
    {
        private static void CreateRoomPrefabs()
        {
            _startRoomPrefab = CreateRoomPrefab(
                "StartRoom",
                RoomType.Start,
                new Color(0.82f, 0.92f, 1f),
                new Color(0.9f, 0.95f, 1f),
                new Color(0.24f, 0.3f, 0.4f));

            _combatRoomPrefab = CreateRoomPrefab(
                "CombatRoom",
                RoomType.Combat,
                Color.white,
                Color.white,
                new Color(0.34f, 0.08f, 0.12f));

            _treasureRoomPrefab = CreateRoomPrefab(
                "TreasureRoom",
                RoomType.Treasure,
                new Color(1f, 0.96f, 0.8f),
                new Color(1f, 0.93f, 0.74f),
                new Color(0.55f, 0.4f, 0.1f));

            _shopRoomPrefab = CreateRoomPrefab(
                "ShopRoom",
                RoomType.Shop,
                new Color(0.86f, 1f, 0.88f),
                new Color(0.84f, 1f, 0.86f),
                new Color(0.18f, 0.36f, 0.22f));

            _bossRoomPrefab = CreateRoomPrefab(
                "BossRoom",
                RoomType.Boss,
                new Color(1f, 0.82f, 0.82f),
                new Color(1f, 0.76f, 0.76f),
                new Color(0.4f, 0.04f, 0.08f));
        }

        private static Room CreateRoomPrefab(
            string name,
            RoomType type,
            Color floorTint,
            Color wallTint,
            Color carpetTint)
        {
            GameObject root = new GameObject(name);
            Room room = root.AddComponent<Room>();
            SetVector2(room, "roomSize", new Vector2(18f, 10f));

            CreateRoomFloor(root.transform, floorTint, carpetTint, type);
            CreateRoomWalls(root.transform, wallTint);

            Transform center = CreateAnchor(root.transform, "Center", Vector2.zero, 0f);
            Transform playerSpawn = CreateAnchor(root.transform, "PlayerSpawn", new Vector2(0f, -2.4f), 0f);

            Transform north = CreateAnchor(root.transform, "DoorAnchor_North", new Vector2(0f, 5f), 0f);
            Transform south = CreateAnchor(root.transform, "DoorAnchor_South", new Vector2(0f, -5f), 0f);
            Transform east = CreateAnchor(root.transform, "DoorAnchor_East", new Vector2(9f, 0f), 90f);
            Transform west = CreateAnchor(root.transform, "DoorAnchor_West", new Vector2(-9f, 0f), 90f);

            Transform[] spawnPoints =
            {
                CreateAnchor(root.transform, "Spawn_0", new Vector2(0f, 1.7f), 0f),
                CreateAnchor(root.transform, "Spawn_1", new Vector2(-4.8f, 2.6f), 0f),
                CreateAnchor(root.transform, "Spawn_2", new Vector2(4.8f, 2.6f), 0f),
                CreateAnchor(root.transform, "Spawn_3", new Vector2(-4.8f, -2.4f), 0f),
                CreateAnchor(root.transform, "Spawn_4", new Vector2(4.8f, -2.4f), 0f),
                CreateAnchor(root.transform, "Spawn_5", new Vector2(0f, -3.1f), 0f),
                CreateAnchor(root.transform, "Spawn_6", new Vector2(-7.2f, 0f), 0f),
                CreateAnchor(root.transform, "Spawn_7", new Vector2(7.2f, 0f), 0f)
            };

            SetObject(room, "centerPoint", center);
            SetObject(room, "playerSpawnPoint", playerSpawn);
            SetObject(room, "northDoorAnchor", north);
            SetObject(room, "southDoorAnchor", south);
            SetObject(room, "eastDoorAnchor", east);
            SetObject(room, "westDoorAnchor", west);
            SetArray(room, "enemySpawnPoints", spawnPoints);
            SetArray(room, "enemyPrefabs", _enemyPrefabs);
            SetArray(room, "bossPrefabs", _bossPrefabs);
            SetObject(room, "spawnEffectPrefab", _hitEffectPrefab);

            AddRoomTorches(root.transform, type);

            switch (type)
            {
                case RoomType.Start:
                    SetInt(room, "minEnemies", 0);
                    SetInt(room, "maxEnemies", 0);
                    SetInt(room, "minObstacles", 0);
                    SetInt(room, "maxObstacles", 0);

                    AddPickup(root.transform, _coinPrefab, new Vector2(-3.5f, -3.2f));
                    AddPickup(root.transform, _coinPrefab, new Vector2(-2.6f, -3.8f));
                    AddPickup(root.transform, _coinPrefab, new Vector2(3.5f, -3.2f));
                    AddPickup(root.transform, _keyPickupPrefab, new Vector2(-6.8f, 3.1f));
                    AddPickup(root.transform, _bombPickupPrefab, new Vector2(6.8f, 3.1f));
                    break;

                case RoomType.Combat:
                    SetInt(room, "minEnemies", 2);
                    SetInt(room, "maxEnemies", 4);
                    SetInt(room, "minObstacles", 1);
                    SetInt(room, "maxObstacles", 3);
                    break;

                case RoomType.Treasure:
                    SetInt(room, "minEnemies", 0);
                    SetInt(room, "maxEnemies", 0);
                    SetInt(room, "minObstacles", 0);
                    SetInt(room, "maxObstacles", 0);

                    AddItemPedestal(root.transform, room, new Vector2(0f, -0.2f));
                    AddPickup(root.transform, _coinPrefab, new Vector2(-6.4f, -3.4f));
                    AddPickup(root.transform, _coinPrefab, new Vector2(6.4f, -3.4f));
                    break;

                case RoomType.Shop:
                    SetInt(room, "minEnemies", 0);
                    SetInt(room, "maxEnemies", 0);
                    SetInt(room, "minObstacles", 0);
                    SetInt(room, "maxObstacles", 0);

                    AddShopItems(root.transform, room);
                    break;

                case RoomType.Boss:
                    SetInt(room, "minEnemies", 0);
                    SetInt(room, "maxEnemies", 0);
                    SetInt(room, "minObstacles", 0);
                    SetInt(room, "maxObstacles", 1);

                    SetObject(room, "floorHatchPrefab", _hatchPrefab);
                    SetObject(room, "bossRewardHeart", _fullHeartPrefab);
                    SetObject(room, "bossRewardCoin", _coinPrefab);
                    break;
            }

            GameObject prefab = SavePrefab(root, $"{PrefabDir}/Dungeon/{name}.prefab");
            return prefab.GetComponent<Room>();
        }

        private static void CreateRoomFloor(
            Transform parent,
            Color floorTint,
            Color carpetTint,
            RoomType type)
        {
            GameObject floor = new GameObject("Floor");
            floor.transform.SetParent(parent, false);

            SpriteRenderer renderer = floor.AddComponent<SpriteRenderer>();
            renderer.sprite = _floorTile;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            renderer.size = new Vector2(18f, 10f);
            renderer.sortingOrder = -10;
            renderer.color = floorTint;

            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            GameObject carpet = new GameObject("Carpet");
            carpet.transform.SetParent(parent, false);
            carpet.transform.localPosition = new Vector3(0f, 0.15f, 0f);

            SpriteRenderer carpetRenderer = carpet.AddComponent<SpriteRenderer>();
            carpetRenderer.sprite = _floorTile;
            carpetRenderer.drawMode = SpriteDrawMode.Tiled;
            carpetRenderer.tileMode = SpriteTileMode.Continuous;
            carpetRenderer.size = type == RoomType.Boss
                ? new Vector2(14f, 7f)
                : type == RoomType.Shop
                    ? new Vector2(12f, 5.2f)
                    : new Vector2(12.5f, 5.5f);
            carpetRenderer.sortingOrder = -9;
            carpetRenderer.color = carpetTint;

            if (_spriteMaterial != null)
                carpetRenderer.sharedMaterial = _spriteMaterial;

            SetObject(
                parent.GetComponent<Room>(),
                "carpetRenderer",
                carpetRenderer);
        }

        private static void CreateRoomWalls(Transform parent, Color tint)
        {
            // Hueco de 2.2 unidades en el centro de cada muro.
            const float horizontalLength = 7.9f;
            const float horizontalCenter = 5.05f;
            const float verticalLength = 3.9f;
            const float verticalCenter = 3.05f;

            CreateWall(parent, "Wall_North_Left", new Vector2(-horizontalCenter, 5f), new Vector2(horizontalLength, 0.5f), tint);
            CreateWall(parent, "Wall_North_Right", new Vector2(horizontalCenter, 5f), new Vector2(horizontalLength, 0.5f), tint);
            CreateWall(parent, "Wall_South_Left", new Vector2(-horizontalCenter, -5f), new Vector2(horizontalLength, 0.5f), tint);
            CreateWall(parent, "Wall_South_Right", new Vector2(horizontalCenter, -5f), new Vector2(horizontalLength, 0.5f), tint);

            CreateWall(parent, "Wall_East_Top", new Vector2(9f, verticalCenter), new Vector2(0.5f, verticalLength), tint);
            CreateWall(parent, "Wall_East_Bottom", new Vector2(9f, -verticalCenter), new Vector2(0.5f, verticalLength), tint);
            CreateWall(parent, "Wall_West_Top", new Vector2(-9f, verticalCenter), new Vector2(0.5f, verticalLength), tint);
            CreateWall(parent, "Wall_West_Bottom", new Vector2(-9f, -verticalCenter), new Vector2(0.5f, verticalLength), tint);

            // Esquinas macizas: evitan huecos visuales entre muros.
            CreateWall(parent, "Corner_NE", new Vector2(8.85f, 4.85f), new Vector2(0.7f, 0.7f), tint, false);
            CreateWall(parent, "Corner_NW", new Vector2(-8.85f, 4.85f), new Vector2(0.7f, 0.7f), tint, false);
            CreateWall(parent, "Corner_SE", new Vector2(8.85f, -4.85f), new Vector2(0.7f, 0.7f), tint, false);
            CreateWall(parent, "Corner_SW", new Vector2(-8.85f, -4.85f), new Vector2(0.7f, 0.7f), tint, false);

            // Marcos decorativos junto a las aberturas.
            CreateWallFrame(parent, new Vector2(-1.24f, 5f), new Vector2(0.18f, 0.75f), tint);
            CreateWallFrame(parent, new Vector2(1.24f, 5f), new Vector2(0.18f, 0.75f), tint);
            CreateWallFrame(parent, new Vector2(-1.24f, -5f), new Vector2(0.18f, 0.75f), tint);
            CreateWallFrame(parent, new Vector2(1.24f, -5f), new Vector2(0.18f, 0.75f), tint);
            CreateWallFrame(parent, new Vector2(9f, -1.24f), new Vector2(0.75f, 0.18f), tint);
            CreateWallFrame(parent, new Vector2(9f, 1.24f), new Vector2(0.75f, 0.18f), tint);
            CreateWallFrame(parent, new Vector2(-9f, -1.24f), new Vector2(0.75f, 0.18f), tint);
            CreateWallFrame(parent, new Vector2(-9f, 1.24f), new Vector2(0.75f, 0.18f), tint);
        }

        private static void CreateWall(
            Transform parent,
            string name,
            Vector2 center,
            Vector2 size,
            Color tint,
            bool withCollider = true)
        {
            GameObject wall = new GameObject(name);
            wall.layer = ObstacleLayer;
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = center;

            SpriteRenderer renderer = wall.AddComponent<SpriteRenderer>();
            renderer.sprite = _wallTile;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            renderer.size = size;
            renderer.sortingOrder = 0;
            renderer.color = tint;

            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;

            if (withCollider)
            {
                BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
                collider.size = size;
            }
        }

        private static void CreateWallFrame(Transform parent, Vector2 center, Vector2 size, Color tint)
        {
            GameObject frame = new GameObject("DoorFrame");
            frame.transform.SetParent(parent, false);
            frame.transform.localPosition = center;

            SpriteRenderer renderer = frame.AddComponent<SpriteRenderer>();
            renderer.sprite = _wallTile;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            renderer.size = size;
            renderer.sortingOrder = 1;
            renderer.color = Color.Lerp(tint, new Color(0.45f, 0.28f, 0.12f), 0.45f);

            if (_spriteMaterial != null)
                renderer.sharedMaterial = _spriteMaterial;
        }

        private static void AddRoomTorches(Transform parent, RoomType type)
        {
            if (_torchPrefab == null)
                return;

            Vector2[] positions;
            if (type == RoomType.Boss)
            {
                positions = new[]
                {
                    new Vector2(-7.9f, 4.35f),
                    new Vector2(7.9f, 4.35f),
                    new Vector2(-7.9f, -4.35f),
                    new Vector2(7.9f, -4.35f)
                };
            }
            else
            {
                positions = new[]
                {
                    new Vector2(-7.9f, 4.35f),
                    new Vector2(7.9f, 4.35f)
                };
            }

            foreach (Vector2 position in positions)
            {
                GameObject torch = (GameObject)PrefabUtility.InstantiatePrefab(_torchPrefab, parent);
                torch.transform.localPosition = position;
            }
        }

        private static void AddItemPedestal(Transform parent, Room room, Vector2 position)
        {
            if (_pedestalPrefab == null)
                return;

            GameObject pedestalObject = (GameObject)PrefabUtility.InstantiatePrefab(_pedestalPrefab, parent);
            pedestalObject.transform.localPosition = position;

            ItemPedestal pedestal = pedestalObject.GetComponent<ItemPedestal>();
            SetObject(room, "itemPedestal", pedestal);
        }

        private static void AddShopItems(Transform parent, Room room)
        {
            if (_shopItemPrefab == null)
                return;

            float[] positions = { -4.8f, 0f, 4.8f };
            ShopItem[] items = new ShopItem[positions.Length];

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject shopObject = (GameObject)PrefabUtility.InstantiatePrefab(_shopItemPrefab, parent);
                shopObject.transform.localPosition = new Vector2(positions[i], -0.3f);

                ShopItem item = shopObject.GetComponent<ShopItem>();
                items[i] = item;
                SetInt(item, "price", 15);
            }

            SetArray(room, "shopItems", items);
        }

        private static Transform CreateAnchor(Transform parent, string name, Vector2 localPosition, float rotationZ)
        {
            GameObject anchor = new GameObject(name);
            anchor.transform.SetParent(parent, false);
            anchor.transform.localPosition = localPosition;
            anchor.transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            return anchor.transform;
        }

        private static void AddPickup(Transform parent, GameObject prefab, Vector2 localPosition)
        {
            if (prefab == null)
                return;

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.transform.localPosition = localPosition;
        }
    }
}
#endif
