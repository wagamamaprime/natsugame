using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class UpgradeData
{
    public UpgradeType type;

    [Header("表示")]
    public string displayName;
    public Sprite icon;

    [TextArea]
    public string effectDescription;

    [Header("効果")]
    public int baseValue;           // 初期効果
    public float valuePerLevel;       // レベルごとの増加
    public int maxLevel;

}

public enum CostType
{
    Linear,                         // 足し算
    Exponential,                    // 倍率
    CustomA,                        // カスタム設定
    CustomB,                        // カスタム設定
}