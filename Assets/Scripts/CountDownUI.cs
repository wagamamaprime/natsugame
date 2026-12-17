using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CountDownUI : MonoBehaviour
{
    public TMP_Text countdownText;
    public float interval = 1f;
    public Image fadePanel;
    public GameController gameController;

    public AudioClip countSE;
    public AudioClip startSE;

    public IEnumerator PlayCountdown()
    {
        // 3 -> 2 -> 1 -> START
        int[] values = new int[] { 3, 2, 1 };

        foreach (var v in values)
        {
            if (countdownText != null)
            {
                countdownText.text = v.ToString();
            } 
            AudioManager.instance.PlaySE(countSE, 1f);
            yield return StartCoroutine(PlayAnimation(v.ToString(), interval));
        }

        AudioManager.instance.PlaySE(startSE, 1.2f);
        StartCoroutine(PlayAnimation("START", 0.7f));
        // STARTと同時にゲーム開始
        gameController.StartGame();
        yield return new WaitForSeconds(interval);
        countdownText.gameObject.SetActive(true);
        countdownText.text = "START";

        //yield return null;
        if (countdownText != null)
        {
            countdownText.text = "";
        }

        countdownText.gameObject.SetActive(false);
    }

    IEnumerator PlayAnimation(string text, float duration)
    {
        if (countdownText == null) yield break;

        countdownText.gameObject.SetActive(true);
        countdownText.text = text;

        countdownText.transform.localScale = Vector3.one * 0.5f;

        Color color = countdownText.color;
        color.a = 1f;
        countdownText.color = color;

        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            float scale = Mathf.Lerp(0.5f, 1.2f, t);
            countdownText.transform.localScale = Vector3.one * scale;

            if (t > 0.5f)
            {
                float fade = Mathf.Lerp(1f, 0f, (t - 0.5f) * 2f);
                color.a = fade;
                countdownText.color = color;
            }

            yield return null;
        }
    }
}