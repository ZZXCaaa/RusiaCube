using System;
using E_GridTable;
using Source.GameManager;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Source.Gameplay
{
    public class InputController:MonoBehaviour
    {
        [SerializeField]
        private InputActionAsset inputAction;
        private InputActionMap B_inputAction;
        private InputAction B_HardDrop;
        private InputAction B_RightPiece;
        private InputAction B_LeftPiece;
        private InputAction B_RotatePiece;
        private InputAction B_SoftDrop;
        private InputAction ESC_inputAction;
        E_Command _command;
        [SerializeField] private BordController bordController;

        private void Awake()
        {
            bordController = GetComponent<BordController>();
            B_inputAction = inputAction.FindActionMap("B_HardDrop");
            B_HardDrop    = B_inputAction.FindAction("B_A_HardDrop");
            B_RightPiece  = B_inputAction.FindAction("B_A_RightPiece");
            B_LeftPiece   = B_inputAction.FindAction("B_A_LeftPiece");
            B_RotatePiece = B_inputAction.FindAction("B_A_RotatePiece");
            B_SoftDrop    = B_inputAction.FindAction("B_A_SorftDrop");
            ESC_inputAction = B_inputAction.FindAction("ESC_Action");
            
        }
        private void OnEnable()
        {
            B_inputAction.Enable();
            if (B_HardDrop != null)
            {
                B_HardDrop.performed += HardDrop;
            }
            
            B_RightPiece.performed  += RightPiece;
            B_LeftPiece.performed   += LeftPiece;
            B_RotatePiece.performed += RotatePiece;
            ESC_inputAction.performed += EscInputAction;
            B_SoftDrop.performed += SoftDrop;
        }
        private void OnDisable()
        {
            B_inputAction.Disable();  // 禁用輸入動作映射
            if (B_HardDrop != null)
            {
                B_HardDrop.performed  -= HardDrop;  // 取消註冊硬降落事件
            }
            B_RightPiece.performed    -= RightPiece;
            B_LeftPiece.performed     -= LeftPiece;
            B_RotatePiece.performed   -= RotatePiece;
            ESC_inputAction.performed -= EscInputAction;
            

        }
        //put sorft down
        private void SoftDrop(InputAction.CallbackContext context)
        {
            _command = E_Command.SoftDrop;
            goCommand(_command);
        }
        //按下空白
        private void HardDrop(InputAction.CallbackContext context)
        {
            _command = E_Command.HardDrop;
            goCommand(_command);
        }
        //按下右
        private void RightPiece(InputAction.CallbackContext context)
        {
            _command = E_Command.MoveRight;
            goCommand(_command);
        }
        //按下左
        private void LeftPiece(InputAction.CallbackContext context)
        {
            _command = E_Command.MoveLeft;
            goCommand(_command);
        }
        //按下 下
        private void RotatePiece(InputAction.CallbackContext context)
        {
            _command = E_Command.Rotate;
            goCommand(_command);
           
        }

        private void EscInputAction(InputAction.CallbackContext context)
        {
            _command = E_Command.ESC;
            goCommand(_command);
        }
        private void goCommand(E_Command command)
        {
            bordController.Judgmentcommand(command);
        }
    }
}