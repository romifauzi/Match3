using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TileCombination
{
    public abstract Vector2 LookUpRange();
    public abstract int Priority();

    public TilePiece[] foundTiles = new TilePiece[0];
    public string id;
    public CombinationResult GetResult()
    {
        CombinationResult result = new CombinationResult();
        result.foundTiles = new List<TilePiece>(foundTiles);
        return result;
    }

    public bool Test(TilePiece tile)
    {
        return tile != null && tile.id == id;
    }
}

public class HorizontalThreeCombination : TileCombination
{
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
}

public class VerticalPossibility : TileCombination
{
    public override Vector2 LookUpRange()
    {
        return new Vector2(2, 3);
    }

    public override int Priority()
    {
        return 1;
    }
}

public class HorizontalPossibility : TileCombination
{
    public override Vector2 LookUpRange()
    {
        return new Vector2(3, 2);
    }

    public override int Priority()
    {
        return 1;
    }
}

public class VerticalFourGridPossibility : TileCombination
{
    public override Vector2 LookUpRange()
    {
        return new Vector2(1, 4);
    }

    public override int Priority()
    {
        return 1;
    }
}

public class HorizontalFourGridPossibility : TileCombination
{
    public override Vector2 LookUpRange()
    {
        return new Vector2(4, 1);
    }

    public override int Priority()
    {
        return 1;
    }
}

public class CombinationResult
{
    public List<TilePiece> foundTiles = new List<TilePiece>();
}
