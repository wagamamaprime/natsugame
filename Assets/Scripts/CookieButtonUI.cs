using UnityEngine;
using UnityEngine.UI;

public class CookieButtonUI : MonoBehaviour
{
    public Button button;

    // �{�^������������
    public void DisableButton()
    {
        button.interactable = false;
    }

    // �{�^���������鏈��
    public void EnableButton()
    {
        button.interactable = true;
    }
}