using UnityEngine;

namespace E_GridTable
{
    public static class WallKickData
    {
        public static readonly Vector2Int[][] JLSTZ =
        {
            //0 -> R
            new Vector2Int[] { new(0, 0), new(-1, 0), new(-1, 1), new(0, -2), new(-1, -2) },

            //R -> 0
            new Vector2Int[] { new(0, 0), new(1, 0), new(1, -1), new(0, 2), new(1, 2) },

            //R -> 2
            new Vector2Int[] { new(0, 0), new(1, 0), new(1, -1), new(0, 2), new(1, 2) },

            //2 -> R
            new Vector2Int[] { new(0, 0), new(-1, 0), new(-1, 1), new(0, -2), new(-1, -2) },

            //2 -> L
            new Vector2Int[] { new(0, 0), new(1, 0), new(1, 1), new(0, -2), new(1, -2) },

            //L -> 2
            new Vector2Int[] { new(0, 0), new(-1, 0), new(-1, -1), new(0, 2), new(-1, 2) },

            //L -> 0
            new Vector2Int[] { new(0, 0), new(-1, 0), new(-1, -1), new(0, 2), new(-1, 2) },

            //0 -> L
            new Vector2Int[] { new(0, 0), new(1, 0), new(1, 1), new(0, -2), new(1, -2) }
        };
        public static readonly Vector2Int[][] I =
        {
            //0 -> R
            new Vector2Int[]{ new(0,0), new(-2,0), new(1,0), new(-2,-1), new(1,2) },

            //R -> 0
            new Vector2Int[]{ new(0,0), new(2,0), new(-1,0), new(2,1), new(-1,-2) },

            //R -> 2
            new Vector2Int[]{ new(0,0), new(-1,0), new(2,0), new(-1,2), new(2,-1) },

            //2 -> R
            new Vector2Int[]{ new(0,0), new(1,0), new(-2,0), new(1,-2), new(-2,1) },

            //2 -> L
            new Vector2Int[]{ new(0,0), new(2,0), new(-1,0), new(2,1), new(-1,-2) },

            //L -> 2
            new Vector2Int[]{ new(0,0), new(-2,0), new(1,0), new(-2,-1), new(1,2) },

            //L -> 0
            new Vector2Int[]{ new(0,0), new(1,0), new(-2,0), new(1,-2), new(-2,1) },

            //0 -> L
            new Vector2Int[]{ new(0,0), new(-1,0), new(2,0), new(-1,2), new(2,-1) }
        };
    }
}