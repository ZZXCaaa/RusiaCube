using System.Collections.Generic;
using UnityEngine;

namespace E_GridTable
{
    public class PieceModel
    {
        public TetrominoData data { get; set; }
        public int rotationIndex{ get; set; }
        public Vector2Int position { get; set; }

        public PieceModel(TetrominoData data , int rotationIndex)
        {
            this.data = data;
            this.rotationIndex = rotationIndex;
        }
        //旋轉邏輯
        public void Rotate(int direction)
        {
            rotationIndex = (rotationIndex + direction) % 4;
        }
        //前進邏輯
        public void Move(Vector2Int offset)
        {
            position += offset;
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