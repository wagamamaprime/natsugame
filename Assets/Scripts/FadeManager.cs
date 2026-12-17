using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeManager : MonoBehaviour
{
    public static FadeManager instance;

    public Image fadeImage;
    public float fadeDuration = 1f;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);

            fadeImage.raycastTarget = false;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    // シーン移動用フェードアウト
    public void FadeToScene(string sceneName)
    {
        StartCoroutine(FadeOut(sceneName));
    }


    IEnumerator FadeOut(string sceneName)
    {
        fadeImage.raycastTarget = true;

        float time = 0f;

        Color color = fadeImage.color;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            color.a = Mathf.Lerp(0f,1f,time/fadeDuration);

            fadeImage.color = color;

            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }


    // シーン表示時フェードイン
    public void FadeInStart()
    {
        StartCoroutine(FadeIn());
    }


    IEnumerator FadeIn()
    {
        if (fadeImage == null)
            yield break;


        Color color = fadeImage.color;

        color.a = 1f;
        fadeImage.color = color;


        fadeImage.raycastTarget = true;


        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            color.a = Mathf.Lerp(1f, 0f, time / fadeDuration);

            fadeImage.color = color;

            yield return null;
        }


        color.a = 0f;
        fadeImage.color = color;


        // フェード終了後はクリックを通す
        fadeImage.raycastTarget = false;
    }
}