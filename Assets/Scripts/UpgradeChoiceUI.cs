using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeChoiceUI : MonoBehaviour
{
    public TMP_Text levelText;
    public TMP_Text titleText;
    public Image iconImage;
    public TMP_Text effectText;
    public TMP_Text valueText;

    private UpgradeType upgradeType;

    public void SetUpgrade(UpgradeType type)
    {
        upgradeType = type;

        UpgradeData data =
            UpgradeManager.instance.GetData(type);

        titleText.text = data.displayName;
        iconImage.sprite = data.icon;
        effectText.text = data.effectDescription;

        int level =
            UpgradeManager.instance.GetLevel(type);

        levelText.text = "Lv." + level;

        float currentValue =
            UpgradeManager.instance.GetValueAtLevel(type, level);

        float nextValue =
            UpgradeManager.instance.GetValueAtLevel(type, level + 1);

        valueText.text =
            "現在: +" + currentValue +
            " → Lv.UP後: +" + nextValue;
    }

    public void OnClick()
    {
        FindObjectOfType<GameController>()
            .SelectUpgrade(upgradeType);
    }
}