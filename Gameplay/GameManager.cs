using System;
using E_GridTable;
using UnityEngine;

namespace Source.GameManager
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        public E_GameState GameState {get; private set; }
        [SerializeField] private BordController boardController;
        [SerializeField] private UIManager uiManager;
        

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            changeGameState(E_GameState.MainMenu);
        }
        public void StartGame()
        {
           // boardController.ResetBoard();
            changeGameState(E_GameState.Playing);
        }
        public void GameOver()
        {
            changeGameState(E_GameState.GameOver);
        }

        public void RestartGame()
        {
            StartGame();
        }

        public void changeGameState(E_GameState newstate)
        {
           GameState = newstate;
           switch (GameState)
           {
               case E_GameState.MainMenu:
                   uiManager.ShowMainMenu();
                   break;
               case E_GameState.Playing:
                   uiManager.ShowGameplayUI();
                   break;
               case E_GameState.GameOver:
                  // uiManager.ShowGameOver();
                   break;
           }
           
        }
    }
}