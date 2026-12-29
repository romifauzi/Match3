using System.Collections.Generic;
using UnityEngine;

namespace Romi.Match3System
{
    public class MatchFinder
    {
        TileCombination[] tileCombinations;
        TilePossibility movesPossibilities;

        // Start is called before the first frame update
        public void Init()
        {
            tileCombinations = new TileCombination[]
            {
                new HorizontalFourCombination(),
                new VerticalFourCombination(),
                new HorizontalThreeCombination(),
                new VerticalThreeCombination()
            };

            movesPossibilities = new TilePossibility();
        }

        public CombinationResult[] FindCombinations(TilePiece[,] tiles)
        {
           var results = new List<CombinationResult>();

            foreach (var tile in tiles)
            {
                foreach (var combo in tileCombinations)
                {
                    if (ValidateCombo(combo, tile, tiles))
                    {
                        results.Add(combo.GetResult());
                    }
                }
            }

            return results.ToArray();
        }

        public CombinationResult[] FindPossibilities(TilePiece[,] tiles)
        {
            var results = new List<CombinationResult>();

            foreach (var tile in tiles)
            {
                if (movesPossibilities.Test(tile, tiles, out var result))
                { 
                    LogExt.Log($"FP, Tile Id:{tile?.X},{tile?.Y} Added possiblity {results.Count + 1}");
                    foreach (var p in result)
                    {
                        if (results.Contains(p)) continue;
                        results.Add(p);
                    }
                }
            }

            return results.ToArray();
        }

        bool ValidateCombo(TileCombination combo, TilePiece tile, TilePiece[,] tiles)
        {
            TilePiece[] list = FindRange(tile, tiles, combo.LookUpRange()); //<-- your own lookup code goes here, result should find all eligible tiles

            if (list == null)
                return false;

            if (list.Length < 3)
            {          
                return false;
            }

            combo.id = tile.id; // we check for this color combination        
            combo.foundTiles = list;

            bool test = true; // so far we found eligible tiles, now we test if they fail color test

            foreach (TilePiece item in list)
            {
                if (!combo.Test(item))
                {
                    test = false;
                    break;
                }
            }

            return test;
        }

        TilePiece[] FindRange(TilePiece tile, TilePiece[,] tiles, Vector2 lookUpRange)
        {
            if (tile == null)
                return null;

            var tilesResult = new List<TilePiece>();

            var startX = tile.X;
            var startY = tile.Y;

            var tableWidth = PuzzleManager.TableWidth;
            var tableHeight = PuzzleManager.TableHeight;

            for (var i = startX; i < startX + lookUpRange.x; i++)
            {
                for (var j = startY; j < startY + lookUpRange.y; j++)
                {
                    if (i >= tableWidth || j >= tableHeight)
                        break;

                    if (tiles[i, j] == null)
                    {
                        LogExt.Log("Found null tile in range");
                        return null;
                    }

                    tilesResult.Add(tiles[i, j]);
                }
            }

            return tilesResult.ToArray();
        }
    }
}
