
using System;
using E_GridTable;
using Random = UnityEngine.Random;

namespace Source.Core
{
    public static class PieceFactory
    {
        public static PieceModel CreateRandomPiece()
        {
            int type = Random.Range(1,Enum.GetNames(typeof(E_TetrominoType)).Length);
            E_TetrominoType tetroType = (E_TetrominoType)type;
            TetrominoData data = new TetrominoData();
            data.type = tetroType;
            switch (tetroType)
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
            
            return new PieceModel(data,0);
        }
    }
}