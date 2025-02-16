using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Extensions
{
    public static int GetTileIndex(this TilePiece tile, int tableHeight)
    {
        return tile.index.y + (tile.index.x * tableHeight);
    }

    public static int GetTileIndex(int x, int y, int tableHeight)
    {
        return y + (x * tableHeight);
    }

    public static Vector2Int GetTile2DIndex(int id, int tableWidth, int tableHeight)
    {
        Vector2Int vecIndex = new Vector2Int(id / tableHeight, id % tableWidth);
        return vecIndex;
    }

    public static void DelayedRun(this MonoBehaviour mb, System.Action act, float delay)
    {
        mb.StartCoroutine(DelayedAction(act, delay));
    }

    static IEnumerator DelayedAction(System.Action act, float delay)
    {
        yield return new WaitForSeconds(delay);

        act?.Invoke();
    }

    public static void DelayNextFrame(this MonoBehaviour mb, System.Action act)
    {
        mb.StartCoroutine(DelayNextFrameAction(act));
    }

    static IEnumerator DelayNextFrameAction(System.Action act)
    {
        yield return new WaitForEndOfFrame();

        act?.Invoke();
    }

    public static Vector3 OverrideY(this Vector3 vec, float y)
    {
        vec.y = y;
        return vec;
    }

    public static Vector3 OverrideX(this Vector3 vec, float x)
    {
        vec.x = x;
        return vec;
    }
}
