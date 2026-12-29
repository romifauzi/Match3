using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Romi.Match3System
{
    public abstract class TileCombination
    {
        public abstract Vector2 LookUpRange();
        public abstract int Priority();

        public abstract bool IsHorizontal { get; }

        public TilePiece[] foundTiles = new TilePiece[0];
        public string id;
        public CombinationResult GetResult()
        {
            CombinationResult result = new CombinationResult();
            result.foundTiles = new List<TilePiece>(foundTiles);
            return result;
        }

        public virtual bool Test(TilePiece tile)
        {
            return tile != null && tile.id.Equals(id);
        }
    }

    public class TilePossibility
    {
        private Vector2Int[] directions = new Vector2Int[]
        {
            Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down,
        };

        public bool Test(TilePiece tile, TilePiece[,] tiles, out List<CombinationResult> foundTiles)
        {
            foundTiles = new();

            if (tile == null) return false;

            var foundMatch = 0;
            var debugId = Guid.NewGuid().ToString().Substring(0, 4);

            foreach (var swapDir in directions)
            {
                var swapId = new Vector2Int(tile.X + swapDir.x, tile.Y + swapDir.y);

                if (CheckInvalidIndex(swapId, tiles)) continue;

                var neighborTile = tiles[swapId.x, swapId.y];

                if (neighborTile == null || neighborTile.id.Equals(tile.id)) continue;

                foreach (var testDir in directions)
                {
                    if (Vector2.Dot(testDir, swapDir) == -1) continue;

                    var matchTiles = new List<TilePiece>() { tile };
                    var combinationResult = new CombinationResult();
                    var countMatch = 1;

                    var subDebugId = Guid.NewGuid().ToString().Substring(0, 4);

                    for (int i = 1; i < 3; i++)
                    {
                        var checkId = new Vector2Int(swapId.x + testDir.x * i, swapId.y + testDir.y * i);

                        if (CheckInvalidIndex(checkId, tiles)) continue;

                        var tileToCheck = tiles[checkId.x, checkId.y];

                        LogExt.Log($"[FP {debugId}-{swapDir}-{subDebugId}] i:{i} Cur id: {checkId}, {tileToCheck?.id}");

                        if (tileToCheck != null && tileToCheck.id.Equals(tile.id))
                        {
                            countMatch++;
                            matchTiles.Add(tileToCheck);
                        }
                        else break;
                    }

                    if (countMatch == 3)
                    {
                        LogExt.Log($"[FP {debugId}-{swapDir}-{subDebugId}] Match!: {tile.id} count match: {countMatch}", tile);
                        combinationResult.foundTiles = matchTiles;
                        if (!foundTiles.Contains(combinationResult)) foundTiles.Add(combinationResult);
                        foundMatch++;
                    }
                }

                {
                    var matchTiles = new List<TilePiece>() { tile };
                    var combinationResult = new CombinationResult();
                    var countMatch = 1;
                    for (int i = -1; i < 2; i += 2)
                    {
                        var checkId = swapId;
                        if (swapDir.x == 0)
                        {
                            checkId.x += i;
                        }
                        else
                        {
                            checkId.y += i;
                        }

                        if (CheckInvalidIndex(checkId, tiles)) continue;

                        var tileToCheck = tiles[checkId.x, checkId.y];

                        if (tileToCheck != null && tileToCheck.id.Equals(tile.id))
                        {
                            countMatch++;
                            matchTiles.Add(tileToCheck);
                        }
                    }

                    if (countMatch == 3)
                    {
                        LogExt.Log($"[FP {debugId}-{swapDir}] Found Middle-Neighboring Match!: {tile.id} count match: {countMatch}", tile);
                        combinationResult.foundTiles = matchTiles;
                        if (!foundTiles.Contains(combinationResult)) foundTiles.Add(combinationResult);
                        foundMatch++;
                    }
                }
            }

            LogExt.Log($"[FP {debugId}] match result: {foundMatch}, found tiles length: {foundTiles.Count}");
            return foundTiles.Count > 0;
        }

        private bool CheckInvalidIndex(Vector2Int index, TilePiece[,] tiles)
        {
            return index.x >= tiles.GetLength(0) || index.y >= tiles.GetLength(1) || index.x < 0 || index.y < 0;
        }
    }

    public class HorizontalThreeCombination : TileCombination
    {
        public override bool IsHorizontal => true;

        public override Vector2 LookUpRange()
        {
            return new Vector2(3, 1);
        }

        public override int Priority()
        {
            return 0;
        }
    }

    public class VerticalThreeCombination : TileCombination
    {
        public override Vector2 LookUpRange()
        {
            return new Vector2(1, 3);
        }

        public override int Priority()
        {
            return -1;
        }

        public override bool IsHorizontal => false;
    }

    public class HorizontalFourCombination : TileCombination
    {
        public override Vector2 LookUpRange()
        {
            return new Vector2(4, 1);
        }

        public override int Priority()
        {
            return 2;
        }

        public override bool IsHorizontal => true;
    }

    public class VerticalFourCombination : TileCombination
    {
        public override Vector2 LookUpRange()
        {
            return new Vector2(1, 4);
        }

        public override int Priority()
        {
            return 1;
        }

        public override bool IsHorizontal => false;
    }

    public class CombinationResult : IEquatable<CombinationResult>
    {
        public List<TilePiece> foundTiles = new List<TilePiece>();

        public bool Equals(CombinationResult other)
        {
            if (other == null || foundTiles.Count != other.foundTiles.Count) return false;
            return foundTiles.All(tile => other.foundTiles.Contains(tile));
        }

        public override int GetHashCode()
        {
            return foundTiles.Aggregate(0, (hash, tile) => hash ^ tile.id.GetHashCode());
        }
    }
}
