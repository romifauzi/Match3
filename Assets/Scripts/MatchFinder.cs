using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchFinder
{
    TileCombination[] tileCombinations;
    TileCombination[] movesPossibilities;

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

        movesPossibilities = new TileCombination[]
        {
            new HorizontalPossibility(),
            new VerticalPossibility(),
            new HorizontalFourGridPossibility(),
            new VerticalFourGridPossibility()
        };
    }

    public CombinationResult[] FindCombinations(TilePiece[,] tiles)
    {
        List<CombinationResult> results = new List<CombinationResult>();

        foreach (TilePiece tile in tiles)
        {
            foreach (TileCombination combo in tileCombinations)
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
        List<CombinationResult> results = new List<CombinationResult>();

        foreach (TilePiece tile in tiles)
        {
            foreach (TileCombination combo in movesPossibilities)
            {
                if (ValidatePossibility(combo, tile, tiles))
                {
                    results.Add(combo.GetResult());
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

    bool ValidatePossibility(TileCombination combo, TilePiece tile, TilePiece[,] tiles)
    {
        TilePiece[] list = FindRange(tile, tiles, combo.LookUpRange()); //<-- your own lookup code goes here, result should find all eligible tiles

        if (list == null)
            return false;

        if (list.Length < 4)
        {
            return false;
        }

        combo.id = tile.id; // we check for this color combination        
        if (combo.foundTiles == null || combo.foundTiles != list)
            combo.foundTiles = list;

        // so far we found eligible tiles, now we test if they fail color test
        int tilesMatchA = 0, tilesMatchB = 0;

        bool horizontal = combo.IsHorizontal;

        foreach (TilePiece item in list)
        {
            if (horizontal)
            {
                if (combo.Test(item))
                {
                    if (item.Y == tile.Y)
                        tilesMatchA++;
                    else
                        tilesMatchB++;
                }
            }
            else
            {
                if (combo.Test(item))
                {
                    if (item.X == tile.X)
                        tilesMatchA++;
                    else
                        tilesMatchB++;
                }
            }
        }

        return (tilesMatchA + tilesMatchB >= 3) && tilesMatchA > 0 && tilesMatchB > 0;
    }

    TilePiece[] FindRange(TilePiece tile, TilePiece[,] tiles, Vector2 lookUpRange)
    {
        if (tile == null)
            return null;

        List<TilePiece> tilesResult = new List<TilePiece>();

        int startX = tile.X;
        int startY = tile.Y;

        int tableWidth = PuzzleManager.TableWidth;
        int tableHeight = PuzzleManager.TableHeight;

        for (int i = startX; i < startX + lookUpRange.x; i++)
        {
            for (int j = startY; j < startY + lookUpRange.y; j++)
            {
                if (i >= tableWidth || j >= tableHeight)
                    break;

                if (tiles[i, j] == null)
                    break;

                tilesResult.Add(tiles[i, j]);
            }
        }

        return tilesResult.ToArray();
    }
}
