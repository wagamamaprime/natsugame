using UnityEngine;
using UnityEngine.UI;

public class UpgradeResetButton : MonoBehaviour
{
    public TitleController titleController;
    public void OnClickReset()
    {
        UpgradeManager.instance.ResetAllUpgrades();
        titleController.UpdateUpgradeUI();
    }
}