using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MilkButton : MonoBehaviour
{
    public GameController gameController;
    public StackManager stackManager;

    public Image targetImage;
    public Sprite changeSprite;

    private Sprite originalSprite;
    private bool milkPressed = false;

    public RectTransform movingImage;

    public Vector2 originalPosition;
    public Vector2 milkPosition;

    public float moveDuration = 0.1f;

    void Start()
    {
        if (targetImage != null)
        {
            originalSprite = targetImage.sprite;
        }
    }

    public void OnTap()
    {
        Milk();
    }

    public void Milk()
    {
        if (!gameController.isGameActive) return;

        Debug.Log("milk");

        float power =
            UpgradeManager.instance.GetValue(
                UpgradeType.MilkPower
            );

        stackManager.ReduceStack(power);

        if (!milkPressed)
        {
            milkPressed = true;

            StartCoroutine(ChangeImage());
        }
        else
        {
            targetImage.sprite = changeSprite;
        }
    }

    IEnumerator ChangeImage()
    {
        if (targetImage == null || originalSprite == null || changeSprite == null)
            yield break;

        targetImage.sprite = originalSprite;

        yield return new WaitForSeconds(0.05f);

        targetImage.sprite = changeSprite;
    }

    public void ResetImage()
    {
        if (targetImage == null) return;

        targetImage.sprite = originalSprite;
        milkPressed = false;
    }
}