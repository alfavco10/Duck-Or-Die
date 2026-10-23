using System.Collections.Generic;
using UnityEngine;

namespace DuckOrDie.Dungeon
{
    /// <summary>
    /// Datos lógicos de una sala en la cuadrícula de la mazmorra.
    /// No contiene nada visual: la representación vive en Room.
    /// </summary>
    public class DungeonRoomData
    {
        public Vector2Int GridPosition;
        public RoomType Type = RoomType.Combat;
        public readonly HashSet<DoorDirection> Connections = new HashSet<DoorDirection>();
        public int DistanceFromStart;
        public bool IsVisited;
        public bool IsCleared;
        public Room RoomInstance;

        public bool HasConnection(DoorDirection direction) => Connections.Contains(direction);
        public void Connect(DoorDirection direction) => Connections.Add(direction);
    }
}
