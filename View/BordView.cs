using System.Collections.Generic;
using E_GridTable;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

namespace Source.View
{
    public class BordView : MonoBehaviour
    {
        [SerializeField]
        private Tile[] tiles;
        public Tilemap tilemap;
        [SerializeField]
        private Tilemap ghostTilemap;
        [SerializeField]
        private Tilemap NextTilemap;
        [SerializeField]
        private Tilemap backgroundTilemap;
        
        public void Draw(BoardModel board , PieceModel piece , Vector2Int Ghostpiece )
        {
            tilemap.ClearAllTiles();
            ghostTilemap.ClearAllTiles();
            int[,] grid = board.GetCell();
            for (int i = 0; i < board.width; i++)
            {
                for (int j = 0; j < board.height; j++)
                {
                    if (grid[i, j] != 0)
                    {
                        tilemap.SetTile(new Vector3Int(i,j,0),tiles[grid[i, j]]);
                    }
                }
            }
            foreach (var cell in piece.GetCells(Ghostpiece,piece.rotationIndex))
            {
                ghostTilemap.SetTile(new Vector3Int(cell.x,cell.y,0),tiles[(int)piece.data.type]);
            }
            
            foreach (var cell in piece.GetCells(piece.position, piece.rotationIndex))
            {
                tilemap.SetTile(new Vector3Int(cell.x,cell.y,0),tiles[(int)piece.data.type]);
                
            }
            Vector2Int background;
            background = new Vector2Int(board.width,board.height-1);
            for (int i = 0; i < board.width+1; i++)
            {
                for (int j = 0; j < board.height-1; j++)
                {
                    if (i != 0)
                    {
                        backgroundTilemap.SetTile(new Vector3Int(i-3,j-4,0),tiles[8]);
                    }
                }
            }
            
        }
        public void SetClearFlash(List<int> lines, bool visible, BoardModel board)
        {
            int[,] grid = board.GetCell();
            foreach (int y in lines)
            {
                for (int x = 0; x < board.width; x++)
                {
                    if (grid[x, y] != 0)
                    {
                        if (visible)
                            tilemap.SetTile(new Vector3Int(x, y, 0), tiles[grid[x, y]]);
                        else
                            tilemap.SetTile(new Vector3Int(x, y, 0), null);
                    }
                }
            }
        }
        
        public void DrawNext(PieceModel piece , BoardModel board)
        {
            NextTilemap.ClearAllTiles();

            Vector3Int center = new Vector3Int(board.width+3, board.height/2-2, 0); // 預覽區中心

            foreach (var cell in piece.GetCells(Vector2Int.zero, piece.rotationIndex))
            {
                Vector3Int pos = new Vector3Int(
                    center.x + cell.x,
                    center.y + cell.y,
                    0
                );

                NextTilemap.SetTile(pos, tiles[(int)piece.data.type]);
            }
        }
    }
}