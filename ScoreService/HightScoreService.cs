using UnityEngine;

namespace Source.ScoreService
{
    public class HightScoreService
    {
        private const string HIGHT_SCORE_KEY = "HIGHT_SCORE";

        public int GetHightScore()
        {
            return PlayerPrefs.GetInt(HIGHT_SCORE_KEY, 0);
        }
        public void TrySetHightScore(int score)
        {
            int hightScore = GetHightScore();
            if (score > hightScore)
            {
                PlayerPrefs.SetInt(HIGHT_SCORE_KEY, score);
                PlayerPrefs.Save();
            }
        }

        public void Rest()
        {
            PlayerPrefs.DeleteKey(HIGHT_SCORE_KEY);
        }
    }
}