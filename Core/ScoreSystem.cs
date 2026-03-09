using E_GridTable;

namespace Source.ScoreService
{
    public class ScoreSystem
    {
        private int score { get;  set; }
        private int TotaiLinesCleared { get; set; }
        private int Comble = 0;
        public void AddLinesCleared(int Clearlines)
        {
            if (Clearlines <= 0)
            {
                Comble = 0;
                return;
            }
            
            TotaiLinesCleared += Clearlines;
            int baseScore = GatBaseScore(Clearlines);
            Comble ++;
            int comboBoness = Comble>1?Comble*50:0;
            
            score += (baseScore * Clearlines) + comboBoness;
        }

        private int GatBaseScore(int level)
        {
            switch (level)
            {
                case 1: return 100;
                case 2: return 300;
                case 3: return 500;
                case 4: return 800;
                default: return 0;
            }
            return 0;
        }
        public int GetScore()
        {
            return score;
        }
        public int GetTotaiLinesCleared()
        {
            return TotaiLinesCleared;
        }
        public void Reset()
        {
            score = 0;
            TotaiLinesCleared = 0;
            Comble = 0;
        }
    }
}