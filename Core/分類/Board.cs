using System;
using Source.InterFace;
using Source.ScoreService;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace E_GridTable
{
    public class Board :MonoBehaviour
    {
        private int width = 6;
        private int height = 11;
        public int[,] grid;
        public Tilemap tilemap;
        public Tile[] tile;
        private Piece activePiece;
        [Serialize]
        public Vector2Int RespawnPoint;
        private float dropTimer;
        public float dropInterval = 1.0f;
      

        private ScoreSystem score;
        private LevelSystem level;

      

        private void Awake()
        {
            score = new ScoreSystem();
            //level = new LevelSystem();
            grid = new int[width, height]; 
        }

        private void Start()
        {
            SpawnPiece();
        }

       
        private void Update()
        {
            
            dropTimer += Time.deltaTime;
            dropInterval = level.GetDropInterval();
            if(dropTimer >= dropInterval)
            {
                moveDown();
                dropTimer = 0;
            }
        }
        public bool isFall(int hight)
        {
            for (int j = 0; j < width; j++)
            {
                if (grid[j,hight] == (int)E_GridTable.EMPITY)
                {
                    return false;   
                }
            }
           return true;
        }

        public void HardDrop(InputAction.CallbackContext context)
        {
            ClearPiece(activePiece);
            while (IsValidPosition(activePiece, activePiece.position + Vector2Int.down, activePiece.rotationIndex))
            {
                activePiece.position += Vector2Int.down;
            }
            DrawPiece(activePiece);
            PlacePiece();
            clearLines();
            SpawnPiece();
        }

        public void RightPiece(InputAction.CallbackContext context)
        {
            ClearPiece(activePiece);
            if (IsValidPosition(activePiece, activePiece.position + Vector2Int.right, activePiece.rotationIndex))
            {
                activePiece.position += Vector2Int.right;
            }
            DrawPiece(activePiece);
            
        }
        public void LeftPiece(InputAction.CallbackContext context)
        {
            ClearPiece(activePiece);
            if (IsValidPosition(activePiece, activePiece.position + Vector2Int.left, activePiece.rotationIndex))
            {
                activePiece.position += Vector2Int.left;
            }
            DrawPiece(activePiece);
        }

        public void RotatePiece(InputAction.CallbackContext context)
        {
            ClearPiece(activePiece);
            if (IsValidPosition(activePiece, activePiece.position, (activePiece.rotationIndex+ 1)%4))
            {
                activePiece.rotationIndex = (activePiece.rotationIndex+ 1)%4;
            }
            DrawPiece(activePiece);
        }

        public void moveDown()
        {
            Vector2Int newpos = activePiece.position + Vector2Int.down;
            if (IsValidPosition(activePiece, newpos, activePiece.rotationIndex))
            {
                ClearPiece(activePiece);
                activePiece.position = newpos;
                DrawPiece(activePiece);
            }
            else
            {
                PlacePiece();
                clearLines();
                SpawnPiece();
            }
        }
        public void clearLines()
        {
            int allClerLine = 0;
            for (int i = 0; i < height; i++)
            {
                if (isFall(i))
                {
                    for (int j = 0; j < width; j++)
                    {
                        grid[j, i] = (int)E_GridTable.EMPITY;
                        tilemap.SetTile(new Vector3Int(j, i, 0), null);
                    }
                    DropLinesAbove(i);
                    i--;
                    allClerLine++;
                }
            }
            score.AddLinesCleared(allClerLine);
          //  level.updataLevel(score.TotaiLinesCleared);
        }
        public void SpawnPiece()
        {
            RespawnPoint = new Vector2Int(width/2,height-3);
            int random = UnityEngine.Random.Range(0, 7);
            TetrominoData data = new TetrominoData();
            data.type = (E_TetrominoType)random;
            switch (data.type)
            {
                case E_TetrominoType.I:
                    data.shape = TetrominoDataBase.creatI().shape;
                    break;
                case E_TetrominoType.J:
                    data.shape = TetrominoDataBase.creatJ().shape;
                    break;
                case E_TetrominoType.L:
                    data.shape = TetrominoDataBase.creatL().shape;
                    break;
                case E_TetrominoType.O:
                    data.shape = TetrominoDataBase.creatO().shape;
                    break;
                case E_TetrominoType.S:
                    data.shape = TetrominoDataBase.creatS().shape;
                    break;
                case E_TetrominoType.T:
                    data.shape = TetrominoDataBase.creatT().shape;
                    break;
                case E_TetrominoType.Z:
                    data.shape = TetrominoDataBase.creatZ().shape;   
                    break;
            }
            
            activePiece = new Piece(data);
            if (IsValidPosition(activePiece, RespawnPoint, 0))
            {
                activePiece.position = RespawnPoint;
                activePiece.rotationIndex = 0;
                DrawPiece(activePiece);
            }

        }
        public void PlacePiece()
        {
            foreach (Vector2Int cell in activePiece.GetCells(activePiece.position, activePiece.rotationIndex))
            {
                grid[cell.x, cell.y] = (int)activePiece.data.type;
            }
        }
        public bool IsInsideGrid(int x, int y)
        {
            return x>=0 && x<width
                        && y>=0 && y<height;
        }

        public bool IsCallEmpty(int x, int y)
        {
            return grid[x, y] == (int)E_GridTable.EMPITY;
        }
        public bool IsValidPosition(Piece pice, Vector2Int position, int rotation)
        {
            foreach (var cell in pice.GetCells(position, rotation))
            {
                if (!IsInsideGrid(cell.x, cell.y))
                {
                    //Debug.Log("Out of Grid");
                    return false;
                }

                if (!IsCallEmpty(cell.x, cell.y))
                {
                    return false; 
                }
            }
            return true;
        }
        
        
        public void DrawPiece(Piece piece)
        {
            foreach (Vector2Int cell in piece.GetCells(piece.position, piece.rotationIndex))
            {
                tilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), tile[(int)piece.data.type]);
                
            }
        }

        public void ClearPiece(Piece piece)
        {
            foreach (Vector2Int cell in piece.GetCells(piece.position, piece.rotationIndex))
            {
                tilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), null);
            }
        }

        public void DropLinesAbove(int hightY)
        {
            for (int y = hightY + 1; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    grid[x, y - 1] = grid[x, y];

                    if (grid[x, y] == (int)E_GridTable.EMPITY)
                    {
                        tilemap.SetTile(new Vector3Int(x, y - 1, 0), null);
                    }
                    else
                    {
                        tilemap.SetTile(new Vector3Int(x, y - 1, 0), tile[grid[x, y]]);
                    }
                }
            }

            // 清空最上面一行
            for (int x = 0; x < width; x++)
            {
                grid[x, height - 1] = (int)E_GridTable.EMPITY;
                tilemap.SetTile(new Vector3Int(x, height - 1, 0), null);
            }
        }
    }
}