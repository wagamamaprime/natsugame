using UnityEngine;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager instance;

    public List<UpgradeData> upgradeList;

    Dictionary<UpgradeType, UpgradeData> dataMap;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            Initialize();

            dataMap = new Dictionary<UpgradeType, UpgradeData>();

            foreach (var data in upgradeList)
            {
                dataMap[data.type] = data;
                Debug.Log("登録: " + data.type);
            }

            // TODO テスト用
            PlayerPrefs.SetInt("COIN", 100);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //=========================
    // 初期化
    //=========================
    void Initialize()
    {
        foreach (UpgradeType type in System.Enum.GetValues(typeof(UpgradeType)))
        {
            string key = GetKey(type);

            if (!PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.SetInt(key, 1);
            }
        }

        if (!PlayerPrefs.HasKey("COIN"))
        {
            PlayerPrefs.SetInt("COIN", 0);
        }
    }

    //=========================
    // PlayerPrefsキー
    //=========================
    string GetKey(UpgradeType type)
    {
        return type.ToString();
    }

    //=========================
    // レベル取得
    //=========================
    public int GetLevel(UpgradeType type)
    {
        return PlayerPrefs.GetInt(GetKey(type), 1);
    }

    //=========================
    // 現在の効果値を取得
    //=========================
    public float GetValue(UpgradeType type)
    {
        if (!dataMap.ContainsKey(type))
        {
            Debug.LogError("未登録: " + type);
            return 0;
        }

        var data = dataMap[type];
        int level = GetLevel(type);

        return data.baseValue + ((level - 1) * data.valuePerLevel);
    }

    //=========================
    // 指定レベル時の効果値を取得
    //=========================
    public float GetValueAtLevel(UpgradeType type, int level)
    {
        if (!dataMap.ContainsKey(type))
        {
            Debug.LogError("未登録: " + type);
            return 0;
        }

        var data = dataMap[type];

        return data.baseValue + ((level - 1) * data.valuePerLevel);
    }

    //=========================
    // 無料アップグレード
    //=========================
    public void FreeUpgrade(UpgradeType type)
    {
        int level = GetLevel(type);
        UpgradeData data = GetData(type);
        
        if (level >= data.maxLevel)
        {
            Debug.Log("最大レベルです: " + type);
            return;
        }

        level++;

        PlayerPrefs.SetInt(GetKey(type), level);
        PlayerPrefs.Save();

        Debug.Log("アップグレード: " + type + " Lv." + level);
    }

    //=========================
    // UpgradeData取得
    //=========================
    public UpgradeData GetData(UpgradeType type)
    {
        if (!dataMap.ContainsKey(type))
        {
            Debug.LogError("未登録: " + type);
            return null;
        }

        return dataMap[type];
    }

    //=========================
    // 全アップグレードリセット
    //=========================
    public void ResetAllUpgrades()
    {
        foreach (var data in upgradeList)
        {
            PlayerPrefs.SetInt(data.type.ToString(), 1);
        }

        PlayerPrefs.Save();

        Debug.Log("アップグレードを全てリセットしました");
    }
}