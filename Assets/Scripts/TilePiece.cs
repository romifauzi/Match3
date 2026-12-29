using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Romi.Match3System
{
    public class TilePiece : MonoBehaviour
    {
        public Vector2Int index;
        public string id;

        public int X => index.x;
        public int Y => index.y;

        public void TileSetup(Sprite sprite, string id)
        {
            name = id;
            GetComponent<SpriteRenderer>().sprite = sprite;
            this.id = id;
        }

        public void SetIndex(int x, int y)
        {
            index = new Vector2Int(x, y);
        }

        public void SetIndex(Vector2Int newIndex)
        {
            index = newIndex;
        }
    }
}
