using UnityEngine;
public class UIManager : UnityEngine.MonoBehaviour
{
    [SerializeField]
    private GameObject mainMenuPanel;
    [SerializeField]
    private GameObject gamePlayPanel;
    [SerializeField]
    private GameObject gameOverPanel;
    [SerializeField]
    private GameObject pasuePanel;
    [SerializeField] 
    private TMPro.TextMeshProUGUI highScoreText;
    
    public void ShowMainMenu()
    {
       
        //gamePlayPanel.SetActive(false);
        pasuePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        //mainMenuPanel.SetActive(false);
    }

    public void ShowGameplayUI()
    {
       // mainMenuPanel.SetActive(false);
       // gamePlayPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        pasuePanel.SetActive(false);
    }

    public void ShowGameOver(int hightScore)
    {
    //   mainMenuPanel.SetActive(false);
    //   gamePlayPanel.SetActive(false);
    
       highScoreText.text = "Hight Score: " + hightScore;
       pasuePanel.SetActive(false);
       gameOverPanel.SetActive(true);
    }

    public void ShowPause()
    {
        //mainMenuPanel.SetActive(false);
        //gamePlayPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        pasuePanel.SetActive(true);
    }
    
}