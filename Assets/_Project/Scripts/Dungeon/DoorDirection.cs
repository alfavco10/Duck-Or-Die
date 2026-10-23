using UnityEngine;

namespace DuckOrDie.Dungeon
{
    public enum DoorDirection
    {
        North = 0,
        East = 1,
        South = 2,
        West = 3
    }

    public static class DoorDirectionExtensions
    {
        public static readonly DoorDirection[] All =
        {
            DoorDirection.North,
            DoorDirection.East,
            DoorDirection.South,
            DoorDirection.West
        };

        public static Vector2Int ToVector(this DoorDirection direction)
        {
            switch (direction)
            {
                case DoorDirection.North: return Vector2Int.up;
                case DoorDirection.East: return Vector2Int.right;
                case DoorDirection.South: return Vector2Int.down;
                case DoorDirection.West: return Vector2Int.left;
                default: return Vector2Int.zero;
            }
        }

        public static DoorDirection Opposite(this DoorDirection direction)
        {
            switch (direction)
            {
                case DoorDirection.North: return DoorDirection.South;
                case DoorDirection.East: return DoorDirection.West;
                case DoorDirection.South: return DoorDirection.North;
                case DoorDirection.West: return DoorDirection.East;
                default: return DoorDirection.South;
            }
        }
    }
}
