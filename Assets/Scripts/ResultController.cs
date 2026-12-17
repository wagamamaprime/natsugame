using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultController : MonoBehaviour
{
    public Text scoreText;
    public Text coinText;


    void Start()
    {
        FadeManager.instance.FadeInStart();
        Debug.Log("獲得コイン:" + PlayerPrefs.GetInt("GetCoin", -1));
        int score = PlayerPrefs.GetInt("Score", 0);

        scoreText.text = "スコア : " + score;

        int getCoin = PlayerPrefs.GetInt("GetCoin", 0);
        coinText.text = "獲得コイン : " + getCoin;
    }


    // もう一度ゲーム
    public void OnRetryButton()
    {
        FadeManager.instance.FadeToScene("game");
    }


    // タイトルへ戻る
    public void OnTitleButton()
    {
        FadeManager.instance.FadeToScene("title");
    }
}