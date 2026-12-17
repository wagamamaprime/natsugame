using System.Collections.Generic;
using UnityEngine;

public class UpgradeImageManager : MonoBehaviour
{
    [System.Serializable]
    public class UpgradeImage
    {
        public UpgradeType type;
        public GameObject imageObject;
    }

    public List<UpgradeImage> upgradeImages;

    public void UpdateUpgradeImage(UpgradeType type)
    {
        foreach (var upgradeImage in upgradeImages)
        {
            if (upgradeImage.type == type)
            {
                if (upgradeImage.imageObject != null)
                {
                    upgradeImage.imageObject.SetActive(true);
                }

                return;
            }
        }
    }
}