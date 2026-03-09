using System;
using E_GridTable;
using Source.ScoreService;
using UnityEngine;

namespace Source.Core
{
    public class GameLogic
    {
        private BoardModel boardModel;
        private ScoreSystem scoreSystem;
        private PieceModel activePiece;
        public event Action OnPiecePlaced ;
        public event Action OnGameOver;
        
        public E_GameState GameState {get; private set; } = E_GameState.Playing;
        public GameLogic(BoardModel boardModel,ScoreSystem scoreSystem ,PieceModel piece)
        {
            this.activePiece = piece;
            this.boardModel = boardModel;
            this.scoreSystem = scoreSystem;
            GameState = E_GameState.Playing;
        }
        
        public void Tick()
        {
            if (GameState != E_GameState.Playing) return;
            moveDown(); 
        }
        public void moveDown()
        {
            Vector2Int newpos = activePiece.position + Vector2Int.down;
            if (boardModel.IsValidPosition(activePiece, newpos, activePiece.rotationIndex))
            {
                activePiece.position = newpos;
            }
            else
            {
                boardModel.PlacePiece(activePiece);
                activePiece = null;
                OnPiecePlaced?.Invoke();
            }
        }

        public void trySpawnPiece(PieceModel piece,Vector2Int spawnPosition)
        {
            if (!boardModel.IsValidPosition(piece, spawnPosition, 0))
            {
                GameState = E_GameState.GameOver;
                OnGameOver?.Invoke();
                return;
            }
            activePiece = piece;
            activePiece.position = spawnPosition;
            activePiece.rotationIndex = 0;
        }
        public void HardDrop()
        {
            while (boardModel.IsValidPosition(activePiece, activePiece.position + Vector2Int.down, activePiece.rotationIndex))
            {
                activePiece.position += Vector2Int.down;
            }

            boardModel.PlacePiece(activePiece);
            activePiece = null ;
            OnPiecePlaced?.Invoke();
        }

        public void RightPiece()
        {
            if (boardModel.IsValidPosition(activePiece, activePiece.position + Vector2Int.right, activePiece.rotationIndex))
            {
                activePiece.position += Vector2Int.right;
            }
            
        }
        public void LeftPiece()
        {
            if (boardModel.IsValidPosition(activePiece, activePiece.position + Vector2Int.left, activePiece.rotationIndex))
            {
                activePiece.position += Vector2Int.left;
            }
        }

        public void RotatePiece()
        {
            if (boardModel.IsValidPosition(activePiece, activePiece.position, (activePiece.rotationIndex+ 1)%4))
            {
                activePiece.rotationIndex = (activePiece.rotationIndex+ 1)%4;
            }
        }
        public PieceModel GetActivePiece()
        {
            return activePiece;
        }
        public BoardModel GetBoardModel()
        {
            return boardModel;
        }
        public ScoreSystem GetScoreSystem()
        {
            return scoreSystem;
        }
        public E_GameState SetGameState(E_GameState state)
        {
            return GameState = state;
        }
        public Vector2Int getGhostPosition()
        {
            if (activePiece.position == null)
            {
                return Vector2Int.zero;
            }
            Vector2Int gosepos = activePiece.position;
            while (boardModel.IsValidPosition(activePiece, gosepos+Vector2Int.down, activePiece.rotationIndex))
            {
                gosepos += Vector2Int.down;
            }
            return gosepos;

        }
        public void Rotate()
        {
            int originalRotation = activePiece.rotationIndex;

            activePiece.rotationIndex = (activePiece.rotationIndex + 1 + 4) % 4;

            Vector2Int[] kicks =
                KickData.GetKickData(activePiece.data.type,
                    originalRotation,
                    activePiece.rotationIndex);
            Vector2Int originalPos = activePiece.position;
            foreach (var kick in kicks)
            {
                activePiece.position += kick;

                if (boardModel.IsValidPosition(activePiece, activePiece.position, activePiece.rotationIndex))
                {
                    return;
                }

                activePiece.position = originalPos;
            }

            activePiece.rotationIndex = originalRotation;
        }
    }
}