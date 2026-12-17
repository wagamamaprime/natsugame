using UnityEngine;

public class ChokeUI : MonoBehaviour
{
    public GameObject warning;

    // ‚Ì‚Ç‹l‚Ü‚è‚Ì‰‰o
    public void ShowWarning()
    {
        warning.SetActive(true);
    }

    // ’Êí‚Ì‰‰o
    public void HideWarning()
    {
        warning.SetActive(false);
    }
}