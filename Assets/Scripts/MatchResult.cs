namespace Romi.Match3System
{
    public struct MatchResult
    {
        public string CollapsedTileId;
        public int CollapsedTileAmount;

        public override string ToString()
        {
            return $"Collapsed Tile: {CollapsedTileId}, Collapsed Amount: {CollapsedTileAmount}";
        }
    }
}