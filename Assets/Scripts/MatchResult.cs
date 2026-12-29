using System.Collections.Generic;
using UnityEngine;

namespace Romi.Match3System
{
    public struct MatchResult
    {
        public string CollapsedTileId;
        public int CollapsedTileAmount;
        public List<Vector3> CollapsedPositions { get; internal set; }

        public override string ToString()
        {
            return $"Collapsed Tile: {CollapsedTileId}, Collapsed Amount: {CollapsedTileAmount}";
        }
    }
}