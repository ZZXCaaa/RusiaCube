using System;
using System.Collections.Generic;
using UnityEngine;

namespace E_GridTable
{
    public class BoardModel
    {
        public int width {  get ; set; }
        public int height { get; set; }
        private int[,] grid;
        
        //初始化網格
        public BoardModel(int width, int height)
        {
            this.width = width;
            this.height = height;
            grid = new int[width, height];
        }
        //檢查是否越界
        public bool IsInsideGrid(int x, int y)
        {
            return x>=0 && x<width
                        && y>=0 && y<height;
        }
        //檢查是否為空網格
        public bool IsCallEmpty(int x, int y)
        {
            return grid[x,y] == 0;
        }
        
        //記錄網格
        public void setcell(int x, int y, int value)
        {
            if (!IsInsideGrid(x,y)) return;
            grid[x,y] = value;
        }
        
        //獲取特定網格
        public int GetCell(int x, int y)
        {
            return grid[x, y];
        }
        
        //取得網格
        public int[,] GetCell()
        {
            return grid;
        }
        //清空網格
        public void Clear()
        {
            grid = new int[width,height];
        }
        //判定當前形狀是否越界和超出網格
        public bool IsValidPosition(PieceModel pice, Vector2Int position, int rotation)
        {
            foreach (var cell in pice.GetCells(position, rotation))
            {
                if (!IsInsideGrid(cell.x, cell.y))
                {
                    
                    return false;
                }

                if (!IsCallEmpty(cell.x, cell.y))
                {
                    return false; 
                }
            }
            return true;
        }
        
        
        //檢查是否滿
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
        
        //判定當前形狀是否符合規定
        public void PlacePiece(PieceModel activePiece)
        {
            foreach (Vector2Int cell in activePiece.GetCells(activePiece.position, activePiece.rotationIndex))
            {
                grid[cell.x, cell.y] = (int)activePiece.data.type;
            }
        }
        //向下堆疊
        public void DropLinesAbove(int hightY)
        {
            for (int y = hightY + 1; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    grid[x, y - 1] = grid[x, y];
                }
            }
            // 清空最上面一行
            for (int x = 0; x < width; x++)
            {
                grid[x, height - 1] = (int)E_GridTable.EMPITY;
            }
        }

        public List<int> getIsfill()
        {
            List<int> getIsFill = new List<int>();
            for (int i = 0; i < height; i++)
            {
                if (isFall(i))
                {
                    getIsFill.Add(i);
                }
            }
            return getIsFill;
        }
        
        //清除已滿網格
        public int clearLines()
        {
            int allClerLine = 0;
            for (int i = 0; i < height; i++)
            {
                if (isFall(i))
                {
                    for (int j = 0; j < width; j++)
                    {
                        grid[j, i] = (int)E_GridTable.EMPITY;
                    }
                    DropLinesAbove(i);
                    i--;
                    allClerLine++;
                }
            }
            return allClerLine;
        }
        
    }
}