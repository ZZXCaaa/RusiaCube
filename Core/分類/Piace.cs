using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace E_GridTable
{
    public class Piece
    {
        public TetrominoData data;
        public Vector2Int position;
        public int rotationIndex;

        public Piece(TetrominoData data)
        {
            this.data = data;
            position = Vector2Int.zero;
            rotationIndex = 0;
        }
        public IEnumerable<Vector2Int> GetCells(Vector2Int position, int rotation)
        {
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    if (data.shape[rotation, y, x])
                    {
                        yield return new Vector2Int(
                            position.x + x -1,
                            position.y + y -1
                        );
                    }
                }
            }
        }
        
    }
}