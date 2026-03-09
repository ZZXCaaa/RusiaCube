using E_GridTable;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;

namespace Source.InterFace
{
    public interface I_Board
    {
        void SpawnPiece();
        void PlacePiece();
        bool IsInsideGrid(int x, int y);
        bool IsCallEmpty(int x, int y);
        bool IsValidPosition( Piece pice , Vector2Int position, int rotation);
        void DrawPiece(Piece piece);
        void ClearPiece(Piece piece);
        void DropLinesAbove(int hight);
        void clearLines();
        bool isFall(int hightY);
        
        void HardDrop(InputAction.CallbackContext context);
        void RightPiece(InputAction.CallbackContext context);
        void LeftPiece(InputAction.CallbackContext context);
        void RotatePiece(InputAction.CallbackContext context);
        
        
        //void moveDown();
    }
}