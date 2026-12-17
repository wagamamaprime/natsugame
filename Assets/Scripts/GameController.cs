using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class GameController : MonoBehaviour
{
    [Header("References")]
    public StackManager stackManager;
    public Timer timer;
    public CountDownUI countDownUI;

    public GameObject startText;
    bool waitingStart = true;

    [Header("Game Settings")]
    public float gameDuration;

    public int targetScore = 10;
    public int round = 1;
    public int targetScoreIncrease = 5;

    [HideInInspector] public bool isGameActive = false;
    private float score = 0f;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI normaText;
    public static float finalScore;

    [Header("ボタン管理")]
    public CakeButton cakeButton;
    public CreamButton creamButton;
    public CookieButton cookieButton;
    public PafeButton pafeButton;

    public MilkButton milkButton;
    public RamuneButton ramuneButton;

    private float autoSweetTimer = 0f;
    private float autoDrinkTimer = 0f;

    [Header("Upgrade Choice")]
    public GameObject upgradeChoicePanel;

    public UpgradeChoiceUI upgradeChoice1;
    public UpgradeChoiceUI upgradeChoice2;
    public UpgradeChoiceUI upgradeChoice3;

    private UpgradeType[] upgradeChoices = new UpgradeType[3];

    [Header("Finish Animation")]
    public RectTransform finishImage;
    private float finishMoveDuration = 2f;
    private float finishWaitTime = 0.5f;

    private bool isEnding = false;

    public UpgradeImageManager upgradeImageManager;

    void Start()
    {
        FadeManager.instance.FadeInStart();

        startText.SetActive(true);

        if (upgradeChoicePanel != null)
            upgradeChoicePanel.SetActive(false);
    }

    void Update()
    {
        // クリック待ち
        if (waitingStart)
        {
            normaText.text = "ノルマスコア：" + targetScore;
            if (Input.GetMouseButtonDown(0))
            {
                StartCountdown();
            }

            return;
        }

        if (!isGameActive) return;

        if (timer.IsTimeUp())
        {
            GameTimeUp();
            return;
        }

        AutoSweet();
        AutoDrink();
    }

    //=========================
    // カウントダウン開始
    //=========================
    void StartCountdown()
    {
        waitingStart = false;

        if (startText != null)
            startText.SetActive(false);

        BeginCountdown();
    }

    public void BeginCountdown()
    {
        StartCoroutine(CountdownAndStart());
    }

    IEnumerator CountdownAndStart()
    {
        yield return countDownUI.PlayCountdown();
    }

    //=========================
    // ゲーム開始
    //=========================
    public void StartGame()
    {
        stackManager.ResetStack();

        score = 0f;
        autoSweetTimer = 0f;
        autoDrinkTimer = 0f;

        isGameActive = true;

        scoreText.text = "スコア:" + score.ToString("0.##");

        timer.StartTimer(gameDuration);
    }

    //=========================
    // ゲーム終了判定
    //=========================
    void GameTimeUp()
    {
        isGameActive = false;

        if (score < targetScore)
        {
            GameOver();
        }
        else
        {
            ShowUpgradeChoice();
        }
    }

    void GameOver()
    {
        EndGame();
    }

    //=========================
    // スコア追加
    //=========================
    public void AddScore(float amount = 1f)
    {
        if (!isGameActive) return;

        if (!stackManager.isChoking)
        {
            float bonus =
                UpgradeManager.instance.GetValue(
                    UpgradeType.ScoreBonus
                );

            score += amount * bonus; //スコア倍率

            scoreText.text =
                "スコア:" + score.ToString("0.##");
        }
    }

    //=========================
    // アップグレード選択表示
    //=========================
    void ShowUpgradeChoice()
    {
        if (upgradeChoicePanel == null)
        {
            Debug.LogError("upgradeChoicePanelが設定されていません");
            return;
        }

        List<UpgradeType> allTypes = new List<UpgradeType>();

        foreach (UpgradeType type in System.Enum.GetValues(typeof(UpgradeType)))
        {
            UpgradeData data =
                UpgradeManager.instance.GetData(type);

            if (data == null)
                continue;

            int level =
                UpgradeManager.instance.GetLevel(type);

            // 最大レベルに達している強化は候補から除外
            if (level >= data.maxLevel)
                continue;

            allTypes.Add(type);
        }

        // 選択可能な強化がない場合
        if (allTypes.Count == 0)
        {
            Debug.Log("すべての強化が最大レベルになりました");

            round++;
            targetScore = 2;
                //10 + ((round - 1) * targetScoreIncrease);

            waitingStart = true;

            if (startText != null)
                startText.SetActive(true);

            return;
        }

        // 最大3種類まで候補にする
        int choiceCount =
            Mathf.Min(3, allTypes.Count);

        for (int i = 0; i < choiceCount; i++)
        {
            int index =
                Random.Range(0, allTypes.Count);

            upgradeChoices[i] = allTypes[index];

            allTypes.RemoveAt(index);
        }

        // 使用しない枠を非表示
        upgradeChoice1.gameObject.SetActive(choiceCount >= 1);
        upgradeChoice2.gameObject.SetActive(choiceCount >= 2);
        upgradeChoice3.gameObject.SetActive(choiceCount >= 3);

        if (choiceCount >= 1)
            upgradeChoice1.SetUpgrade(upgradeChoices[0]);

        if (choiceCount >= 2)
            upgradeChoice2.SetUpgrade(upgradeChoices[1]);

        if (choiceCount >= 3)
            upgradeChoice3.SetUpgrade(upgradeChoices[2]);

        upgradeChoicePanel.SetActive(true);
    }

    //=========================
    // アップグレード選択
    //=========================
    public void SelectUpgrade1()
    {
        SelectUpgrade(upgradeChoices[0]);
    }

    public void SelectUpgrade2()
    {
        SelectUpgrade(upgradeChoices[1]);
    }

    public void SelectUpgrade3()
    {
        SelectUpgrade(upgradeChoices[2]);
    }

    public void SelectUpgrade(UpgradeType type)
    {
        Debug.Log("選択した強化: " + type);

        // 無料でアップグレード
        UpgradeManager.instance.FreeUpgrade(type);

        // 取得したアップグレードの画像を表示
        if (upgradeImageManager != null)
        {
            upgradeImageManager.UpdateUpgradeImage(type);
        }

        // 選択画面を閉じる
        upgradeChoicePanel.SetActive(false);

        // 次のラウンド
        round++;

        targetScore =2;
            //10 + ((round - 1) * targetScoreIncrease);

        Debug.Log(
            "次のラウンド: " + round +
            " / 目標スコア: " + targetScore
        );

        // 次のゲーム開始待ちにする
        waitingStart = true;

        if (startText != null)
            startText.SetActive(true);

        // 以下、ボタンの表示について
        if (type == UpgradeType.CookiePower ||
            type == UpgradeType.CookieXPower)
        {
            cookieButton.UpdateButton();
        }

        if (type == UpgradeType.PafePower ||
            type == UpgradeType.PafeXPower)
        {
            pafeButton.UpdateButton();
        }

        if (type == UpgradeType.CakePower ||
            type == UpgradeType.CakeXPower)
        {
            cakeButton.UpdateButton();
        }
    }

    //=========================
    // ゲーム終了
    //=========================
    public void EndGame()
    {
        if (isEnding) return;

        isEnding = true;
        isGameActive = false;

        finalScore = score;

        float coinBonus =
            UpgradeManager.instance.GetValue(
                UpgradeType.CoinBonus
            );

        int getCoin = Mathf.FloorToInt(score * coinBonus);

        PlayerPrefs.SetInt("GetCoin", getCoin);

        int coin = PlayerPrefs.GetInt("COIN", 0);

        coin += getCoin;

        PlayerPrefs.SetInt("COIN", coin);
        PlayerPrefs.SetInt("Score", Mathf.FloorToInt(score));

        PlayerPrefs.Save();

        StartCoroutine(FinishSequence());
    }

    //=========================
    // FINISH演出
    //=========================
    IEnumerator FinishSequence()
    {
        if (finishImage == null)
        {
            Debug.LogError("FinishImageが設定されていません");
            yield break;
        }

        finishImage.gameObject.SetActive(true);

        Vector2 startPosition =
            finishImage.anchoredPosition;

        Vector2 endPosition = new Vector2(
            startPosition.x - 1550f,
            startPosition.y
        );

        float time = 0f;

        while (time < finishMoveDuration)
        {
            time += Time.deltaTime;

            float t = time / finishMoveDuration;

            t = Mathf.SmoothStep(0f, 1f, t);

            finishImage.anchoredPosition =
                Vector2.Lerp(
                    startPosition,
                    endPosition,
                    t
                );

            yield return null;
        }

        finishImage.anchoredPosition = endPosition;

        yield return new WaitForSeconds(finishWaitTime);

        FadeManager.instance.FadeToScene("result");
    }

    //=========================
    // 自動スコア
    //=========================
    void AutoSweet()
    {
        int level =
            UpgradeManager.instance.GetLevel(
                UpgradeType.AutoSweet
            );

        if (level <= 1)
            return;

        float interval =
        UpgradeManager.instance.GetValue(
            UpgradeType.AutoSweet
        );

        autoSweetTimer += Time.deltaTime;

        if (autoSweetTimer < interval)
            return;

        autoSweetTimer = 0f;

        List<System.Action> availableButtons =
            new List<System.Action>();

        if (cakeButton != null)
            availableButtons.Add(cakeButton.OnTap);

        if (creamButton != null)
            availableButtons.Add(creamButton.OnTap);

        if (cookieButton != null &&
            UpgradeManager.instance.GetLevel(UpgradeType.CookiePower) >= 2)
        {
            availableButtons.Add(cookieButton.OnTap);
        }

        if (pafeButton != null)
            availableButtons.Add(pafeButton.OnTap);

        if (availableButtons.Count == 0)
            return;

        int index =
            Random.Range(0, availableButtons.Count);

        availableButtons[index].Invoke();
    }

    //=========================
    // 自動ミルク
    //=========================
    void AutoDrink()
    {
        int level =
            UpgradeManager.instance.GetLevel(
                UpgradeType.AutoDrink
            );

        if (level <= 1)
            return;

        float interval =
        UpgradeManager.instance.GetValue(
            UpgradeType.AutoDrink
        );

        autoDrinkTimer += Time.deltaTime;

        if (autoDrinkTimer < interval)
            return;

        autoDrinkTimer = 0f;

        List<System.Action> availableButtons =
            new List<System.Action>();

        if (milkButton != null)
            availableButtons.Add(milkButton.OnTap);

        if (ramuneButton != null)
            availableButtons.Add(ramuneButton.OnTap);

        if (availableButtons.Count == 0)
            return;

        int index =
            Random.Range(0, availableButtons.Count);

        availableButtons[index].Invoke();
    }
}