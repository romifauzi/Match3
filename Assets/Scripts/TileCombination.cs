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
    public abstract List<MovesPossibilities> Possibilities {get; }

    public override bool Test(TilePiece tile)
    {
        var lookUpInt = new Vector2Int((int)LookUpRange().x, (int)LookUpRange().y);
        var foundTiles2d = foundTiles.Make2DArray(lookUpInt.x, lookUpInt.y);

        var foundMatch = 0;
        var debugId = Guid.NewGuid().ToString().Substring(0, 4);

        foreach (var p in Possibilities)
        {
            var match = true;
            for(var i = 1; i < p.Length; i++)
            {
                var v = p[i];
                var pv = p[i-1];
                var currentTile = foundTiles2d[v.x, v.y];
                var prevTile = foundTiles2d[pv.x, pv.y];
                match &= currentTile != null && prevTile != null && currentTile.id.Equals(prevTile.id);

                if (i == p.Length - 1 && match) foundMatch++;
            }
        }

        Debug.Log($"[FP {debugId}] look up:{lookUpInt}, 2d array length:{foundTiles2d.GetLength(0)}, {foundTiles2d.GetLength(1)}, match result: {foundMatch}");
        return foundMatch > 0;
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
    private List<MovesPossibilities> _possibilities = new(){
        new MovesPossibilities(){
            Possibilities = new Vector2Int[]{new Vector2Int(0,0), new Vector2Int(1,1), new Vector2Int(1,2)},
            NeighborSwapId = new Vector2Int(1,0)
        },
        new MovesPossibilities(){
            Possibilities = new Vector2Int[]{new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(0,2)},
            NeighborSwapId = new Vector2Int(0,0)
        },
        
        new Vector2Int[]{new Vector2Int(0,0), new Vector2Int(1,1), new Vector2Int(0,2)},
        new Vector2Int[]{new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,2)},
        new Vector2Int[]{new Vector2Int(0,2), new Vector2Int(1,1), new Vector2Int(1,0)},
        new Vector2Int[]{new Vector2Int(1,2), new Vector2Int(0,1), new Vector2Int(0,0)},
    };

    public override Vector2 LookUpRange()
    {
        return new Vector2(2, 3);
    }

    public override int Priority()
    {
        return 1;
    }

    public override bool IsHorizontal => false;

    public override List<MovesPossibilities> Possibilities => _possibilities;
}

public class HorizontalPossibility : TilePossibility
{
    private List<Vector2Int[]> _possibilities = new(){
        new Vector2Int[]{new Vector2Int(0,0), new Vector2Int(1,1), new Vector2Int(2,1)},
        new Vector2Int[]{new Vector2Int(0,1), new Vector2Int(1,0), new Vector2Int(2,0)},
        new Vector2Int[]{new Vector2Int(0,1), new Vector2Int(1,0), new Vector2Int(2,1)},
        new Vector2Int[]{new Vector2Int(0,0), new Vector2Int(1,1), new Vector2Int(2,0)},
        new Vector2Int[]{new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,1)},
        new Vector2Int[]{new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(2,0)},
    };

    public override List<Vector2Int[]> Possibilities => _possibilities;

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
    private List<Vector2Int[]> _possibilities = new(){
        new Vector2Int[]{new Vector2Int(0,0), new Vector2Int(0,2), new Vector2Int(0,3)},
        new Vector2Int[]{new Vector2Int(0,0), new Vector2Int(0,1), new Vector2Int(0,3)},
    };

    public override List<Vector2Int[]> Possibilities => _possibilities;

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
    private List<Vector2Int[]> _possibilities = new(){
        new Vector2Int[]{new Vector2Int(0,0), new Vector2Int(2,0), new Vector2Int(3,0)},
        new Vector2Int[]{new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(3,0)},
    };

    public override List<Vector2Int[]> Possibilities => _possibilities;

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

public class MovesPossibilities
{
    public Vector2Int[] Possibilities;
    public Vector2Int NeighborSwapId;
}
