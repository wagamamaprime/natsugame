using UnityEngine;
using UnityEngine.UI;

public class RamuneButton : MonoBehaviour
{
    public GameController gameController;
    public StackManager stackManager;

    public Image targetImage;
    public Sprite changeSprite;

    private bool changed = false;

    public void OnTap()
    {
        if (!gameController.isGameActive) return;
        if (stackManager.isChoking) return;

        float power =
            UpgradeManager.instance.GetValue(
                UpgradeType.RamunePower
            );

        stackManager.ReduceStack(power);

        if (changed) return;

        targetImage.sprite = changeSprite;

        changed = true;
    }
}