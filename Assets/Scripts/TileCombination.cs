using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

public abstract class TilePossibility : TileCombination
{
    public override bool Test(TilePiece tile)
    {
        var lookUpInt = new Vector2Int((int)LookUpRange().x, (int)LookUpRange().y);
        var foundTiles2d = foundTiles.Make2DArray(lookUpInt.x, lookUpInt.y);

        var match = 1;
        var debugId = Guid.NewGuid().ToString().Substring(0, 4);

        for (int x = tile.X + (lookUpInt.x > 1 ? 1 : 0); x < tile.X + lookUpInt.x; x++)
        {
            for (int y = tile.Y + (lookUpInt.y > 1 ? 1 : 0); y < tile.Y + lookUpInt.y; y++)
            {
                var idX = x - tile.X;
                var idY = y - tile.Y;
                Debug.Log($"[FP {debugId}] look up:{lookUpInt}, index: {x},{y} , tile index: {tile.X},{tile.Y}"); 
                //if (idX >= foundTiles2d.GetLength(0) || idY >= foundTiles2d.GetLength(1)) continue;
                var inspectedTile = foundTiles2d[idX, idY];
                Debug.Log($"[FP {debugId}] look up:{lookUpInt}, normalized index: {idX},{idY}, Inspect Id:{inspectedTile?.id}, Tile Id: {tile.id}");
                if (inspectedTile != null && inspectedTile.id.Equals(tile.id)) match++;
            }
        }

        Debug.Log($"[FP {debugId}] look up:{lookUpInt}, 2d array length:{foundTiles2d.GetLength(0)}, {foundTiles2d.GetLength(1)}, match result: {match}");
        return match >= 3;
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

public class VerticalPossibility : TilePossibility
{
    public override Vector2 LookUpRange()
    {
        return new Vector2(2, 3);
    }

    public override int Priority()
    {
        return 1;
    }

    public override bool IsHorizontal => false;
}

public class HorizontalPossibility : TilePossibility
{
    public override Vector2 LookUpRange()
    {
        return new Vector2(3, 2);
    }

    public override int Priority()
    {
        return 1;
    }

    public override bool IsHorizontal => true;
}

public class VerticalFourGridPossibility : TilePossibility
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

public class HorizontalFourGridPossibility : TilePossibility
{
    public override Vector2 LookUpRange()
    {
        return new Vector2(4, 1);
    }

    public override int Priority()
    {
        return 1;
    }

    public override bool IsHorizontal => true;
}

public class CombinationResult
{
    public List<TilePiece> foundTiles = new List<TilePiece>();
}
