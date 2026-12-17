using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CakeButton : MonoBehaviour
{
    public GameController gameController;
    public StackManager stackManager;

    public Image sweetImage;
    public Sprite sweetChangeSprite;

    public GameObject cakeButton;

    public Image standingImage;
    public Sprite standingChangeSprite;

    private Sprite originalSweetSprite;
    private Sprite originalStandingSprite;

    private bool changed = false;

    void Start()
    {
        UpdateButton();

        if (sweetImage != null)
            originalSweetSprite = sweetImage.sprite;

        if (standingImage != null)
            originalStandingSprite = standingImage.sprite;
    }

    public void UpdateButton()
    {
        int level =
            UpgradeManager.instance.GetLevel(
                UpgradeType.CakePower
            );

        cakeButton.SetActive(level >= 2);
        sweetImage.gameObject.SetActive(level >= 2);
    }

    public void OnTap()
    {
        if (!gameController.isGameActive) return;
        if (stackManager.isChoking) return;

        StartCoroutine(ChangeImage());

        float power =
            UpgradeManager.instance.GetValue(
                UpgradeType.CakePower
            )
            *
            UpgradeManager.instance.GetValue(
                UpgradeType.CakeXPower
            );

        gameController.AddScore(power);
        stackManager.AddStack(power);

        if (changed) return;

        // スイーツ画像は変更後のまま
        if (sweetImage != null)
            sweetImage.sprite = sweetChangeSprite;

        changed = true;
    }

    IEnumerator ChangeImage()
    {
        if (
            standingImage == null ||
            originalStandingSprite == null ||
            standingChangeSprite == null
        )
            yield break;

        // 立ち絵を変更
        standingImage.sprite = standingChangeSprite;

        // 0.05秒だけ変更後の画像を表示
        yield return new WaitForSeconds(0.05f);

        // 立ち絵を元に戻す
        standingImage.sprite = originalStandingSprite;
    }

    public void ResetImage()
    {
        changed = false;

        if (sweetImage != null)
            sweetImage.sprite = originalSweetSprite;

        if (standingImage != null)
            standingImage.sprite = originalStandingSprite;
    }
}