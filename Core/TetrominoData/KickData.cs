using UnityEngine;

namespace E_GridTable
{
    public static class KickData
    {
            public static Vector2Int[] GetKickData(E_TetrominoType type, int rotationIndex, int direction)
            {
                int index = rotationIndex * 2;

                if (direction < 0)
                    index++;

                if (type == E_TetrominoType.I)
                    return WallKickData.I[index];

                return WallKickData.JLSTZ[index];
            }
    }
}