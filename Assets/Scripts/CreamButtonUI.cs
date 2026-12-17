using UnityEngine;
using UnityEngine.UI;

public class CreamButtonUI : MonoBehaviour
{
    public Button button;

    // ボタンを消す処理
    public void DisableButton()
    {
        button.interactable = false;
    }

    // ボタンを見せる処理
    public void EnableButton()
    {
        button.interactable = true;
    }
}