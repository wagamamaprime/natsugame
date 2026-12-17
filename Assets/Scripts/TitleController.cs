using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class TitleController : MonoBehaviour
{
    public GameObject creditPanel;
    public GameObject tutorialPanel;
    public GameObject upgradePanel1;
    public GameObject powerupPanel2;

    public TMP_Text coinText;

    public float popupDuration = 0.3f;

    void Start()
    {
        FadeManager.instance.FadeInStart();
        if (creditPanel != null) creditPanel.SetActive(false);
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (upgradePanel1 != null) upgradePanel1.SetActive(false);
    }

    public void OnStartButton()
    {
        UpgradeManager.instance.ResetAllUpgrades();
        FadeManager.instance.FadeToScene("game");
    }

    public void OnTutorialButton()
    {
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            StartCoroutine(PlayPopup(tutorialPanel.transform));
        }
    }

    public void CloseTutorial()
    {
        if (tutorialPanel != null)
        {
            StartCoroutine(ClosePopup(tutorialPanel));
        }
    }

    public void OnCreditButton()
    {
        if (creditPanel != null) creditPanel.SetActive(true);
    }

    public void CloseCredit()
    {
        if (creditPanel != null) creditPanel.SetActive(false);
    }

    public void OnUpgradeButton()
    {
        upgradePanel1.SetActive(true);
        UpdateUpgradeUI();
    }

    public void ShowUpgradePage2()
    {
        upgradePanel1.SetActive(false);
        powerupPanel2.SetActive(true);
    }

    public void CloseUpgrade()
    {
        upgradePanel1.SetActive(false);
    }

    public void UpdateUpgradeUI()
    {
        int coin = PlayerPrefs.GetInt("COIN", 0);
        coinText.text = "コイン: " + coin;
    }

    IEnumerator PlayPopup(Transform target)
    {
        target.localScale = Vector3.zero;

        float time = 0f;

        while (time < popupDuration)
        {
            time += Time.deltaTime;
            float t = time / popupDuration;

            float scale = Mathf.Lerp(0f, 1.05f, Mathf.Sin(t * Mathf.PI * 0.5f));
            target.localScale = Vector3.one * scale;

            yield return null;
        }

        target.localScale = Vector3.one;
    }

    IEnumerator ClosePopup(GameObject panel)
    {
        Transform t = panel.transform;

        float duration = 0.2f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float tValue = time / duration;

            float scale = Mathf.Lerp(1f, 0f, tValue);
            t.localScale = Vector3.one * scale;

            yield return null;
        }

        panel.SetActive(false);
    }
}