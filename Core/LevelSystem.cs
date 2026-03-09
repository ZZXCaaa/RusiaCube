
namespace Source.ScoreService
{
    public class LevelSystem
    {
        public int Level { get; private set; } = 1;

        private int linesPerLevel = 10;

        public void updataLevel(int totalLinesCleared)
        {
            Level = totalLinesCleared / linesPerLevel + 1;
        }
        public float GetDropInterval()
        {
            float interval = 1.0f - (Level*0.08f);
            return interval <0.1f? 0.1f : interval;
        }
        public void Reset()
        {
            Level = 1;
        }
    }
}