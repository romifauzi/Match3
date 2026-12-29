using System.Collections.Generic;
using UnityEngine;

namespace Romi.Match3System
{
    [CreateAssetMenu(fileName ="Layout", menuName = "Match-3 Layout")]
    public class GridTable : ScriptableObject
    {
        public Grid selectedGrid;

        public List<TileCountGoal> tiles = new List<TileCountGoal>();
        public List<Grid> predefineGrid = new List<Grid>();
        public List<Color> predefineGridColor = new List<Color>();
        public int width, height;
        public GridCol[] grids;
    }

    [System.Serializable]
    public class Grid
    {
        public GridType type;
        public Sprite gridSprite;
        public Vector2 gridPos;
    }

    [System.Serializable]
    public class GridCol
    {
        public Grid[] gridRow;
    }

    [System.Serializable]
    public class TileCountGoal
    {
        public Sprite tile;
        public int targetCount;
    }

    public enum GridType
    {
        OCCUPIABLE,
        UNOCCUPIABLE
    }
}
