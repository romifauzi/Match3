namespace Romi.Match3System
{
    /// <summary>
    /// Kinds of tile movement raised by PuzzleManager.OnTileMoved,
    /// so a sound layer can pick the right clip per movement type.
    /// </summary>
    public enum TileMoveType
    {
        /// <summary>Two adjacent tiles swap places.</summary>
        Swap,
        /// <summary>A swap that made no match plays back in reverse.</summary>
        SwapRevert,
        /// <summary>A tile collapses/slides around an unoccupiable gap to fill an empty cell.</summary>
        Collapse,
        /// <summary>The whole board is reshuffled after no moves were possible.</summary>
        Shuffle,
        /// <summary>A tile falls down a column (including a newly spawned tile dropping in).</summary>
        Fall
    }
}