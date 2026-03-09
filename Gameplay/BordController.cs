using System;
using System.Collections;
using System.Collections.Generic;
using E_GridTable;
using NUnit.Framework;
using Source.Core;
using Source.ScoreService;
using Source.View;
using UnityEngine;

namespace Source.GameManager
{
    public class BordController:MonoBehaviour
    {
        private GameLogic gameLogic;
        private Vector2Int spawPosition;
        private float dropTimer;
        private LevelSystem level;
        private BoardModel boardModel; 
        [SerializeField]
        private float dropInterval = 1.0f;
        private PieceModel pieceModel;
        private PieceModel NextpieceModel;
        private ScoreSystem score;
        private HightScoreService hightScoreService;
        private bool IsClearing;
        [SerializeField]
        private BordView bordView;
        [SerializeField]
        UIManager uiManager;
        private Queue<PieceModel> queue;
        private AudioSource[] audioSource;
        private bool isSoftDropping;
     
        
        private void Awake()
        {
            isSoftDropping = false;
            bordView = GetComponent<BordView>();
            uiManager = GetComponent<UIManager>();
            boardModel = new BoardModel(6, 10);
            score = new ScoreSystem();
            level = new LevelSystem(); 
            queue = new Queue<PieceModel>();
            gameLogic = new GameLogic(boardModel,score,pieceModel);
            hightScoreService = new HightScoreService();
            spawPosition = new Vector2Int(boardModel.width/2,boardModel.height-3);
            gameLogic.OnGameOver += HandleGameOver;
            spawmNewpiece();
            NextpieceModel = PieceFactory.CreateRandomPiece();
            gameLogic.OnPiecePlaced += HandlePiecePlaced;
            IsClearing = false;
          
        }

        private void HandlePiecePlaced()
        {
            level.updataLevel(score.GetTotaiLinesCleared());
            if (boardModel.getIsfill().Count> 0)
            {
                List<int> fill = boardModel.getIsfill();
                StartCoroutine(ClearLineAnimaation(fill));
            }
            else
            {
                spawmNewpiece();
            }
           
        }
        private void spawmNewpiece()
        {
            while (queue.Count < 5)
            {
                queue.Enqueue(PieceFactory.CreateRandomPiece());
            }
            pieceModel = queue.Dequeue();
            gameLogic.trySpawnPiece(pieceModel,spawPosition);
            
        }

        private void HandleGameOver()
        {
            hightScoreService.TrySetHightScore(score.GetScore());
            uiManager.ShowGameOver(hightScoreService.GetHightScore());
        }
        private void Update()
        {
            
            if (gameLogic.GameState == E_GameState.Playing && !IsClearing )
            {
                dropTimer += Time.deltaTime;
                if (!isSoftDropping)
                {
                    dropInterval = level.GetDropInterval();
                }
                if(dropTimer >= dropInterval)
                {
                    dropTimer = 0;
                    gameLogic.Tick();
                }
            }
            if (!IsClearing && gameLogic.GetActivePiece() != null)
            {
                bordView.Draw(boardModel,gameLogic.GetActivePiece(),gameLogic.getGhostPosition());
                bordView.DrawNext(queue.Peek(),boardModel);
            }
        }
        

        public void Judgmentcommand(E_Command command)
        {
            if (gameLogic.GameState == E_GameState.GameOver || IsClearing == true ) return;
            switch (command)
            {
                case E_Command.HardDrop:
                    Debug.Log("HardDrop");
                    gameLogic.HardDrop();
                    break;
                case E_Command.MoveRight:
                    Debug.Log("MoveRight");
                    gameLogic.RightPiece();
                    break;
                case E_Command.MoveLeft:
                    Debug.Log("MoveLeft");
                    gameLogic.LeftPiece();
                    break;
                case E_Command.Rotate:
                    Debug.Log("Rotate");
                    gameLogic.Rotate();
                    break;
                case E_Command.ESC:
                    Debug.Log("ESC");
                    togglePause();
                    break;
                case E_Command.SoftDrop :
                    if (!isSoftDropping)
                    {
                        Debug.Log("SoftDrop");
                        isSoftDropping = true;
                        dropInterval =  MathF.Max(0.01f,(dropInterval/2)-0.1f);
                        Debug.Log(dropInterval);
                    }
                    else
                    {
                        Debug.Log("SoftDrop2");
                        isSoftDropping = false;
                        dropInterval = level.GetDropInterval();
                    }
                    break;
                default:
                    Debug.LogError("查無指令");
                    break;
            }
        }

        public void RestartGame()
        {
            gameLogic.OnGameOver -= HandleGameOver;
            gameLogic.OnPiecePlaced -= HandlePiecePlaced;
            boardModel = new BoardModel(6, 10);
            score.Reset();
            level.Reset();
            gameLogic = new GameLogic(boardModel,score,pieceModel);
            spawPosition = new Vector2Int(boardModel.width/2,boardModel.height-3);
            spawmNewpiece();
            gameLogic.OnGameOver += HandleGameOver;
            gameLogic.OnPiecePlaced += HandlePiecePlaced;
            uiManager.ShowGameplayUI();
            NextpieceModel = PieceFactory.CreateRandomPiece();
            IsClearing = false;
            isSoftDropping = false;
        }

        public void togglePause()
        {
            if (E_GameState.GameOver == gameLogic.GameState)
            {
                return;
            }

            if (gameLogic.GameState == E_GameState.Playing)
            {
                gameLogic.SetGameState(E_GameState.Paused);
                uiManager.ShowPause();
            }
            else if(gameLogic.GameState == E_GameState.Paused)
            {
                gameLogic.SetGameState(E_GameState.Playing);
                uiManager.ShowGameplayUI();
            }
        }

        private IEnumerator ClearLineAnimaation(List<int> lines)
        {
            IsClearing = true;
            float duration = 0.2f;
            float timer = 0;
            while (duration> timer)
            {
                bordView.SetClearFlash(lines,Mathf.PingPong(timer * 10f, 1f) > 0.5f,boardModel);
                timer += Time.deltaTime;
                yield return null;
            }
            score.AddLinesCleared( boardModel.clearLines());
            HandlePiecePlaced();
            IsClearing = false;
            yield return null;
        }
    }
}