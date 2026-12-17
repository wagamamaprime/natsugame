using UnityEngine;
using UnityEngine.UI;

public class StackGaugeUI : MonoBehaviour
{
    public Slider slider;
    public Image fillImage;
    public StackManager stackManager;

    Color safeColor = new Color(0.4f, 0.8f, 1.0f); // ���F
    Color warnColor = new Color(1.0f, 0.85f, 0.4f); // ���F
    Color dangerColor = new Color(1.0f, 0.4f, 0.4f); // ��
    void Start()
    {
        UpdateMaxValue();
    }

    void Update()
    {
        UpdateMaxValue();
        float value = stackManager.stack;
        slider.value = value;

        float ratio = (float)value / stackManager.maxStack;

        // �F�ω�
        if (ratio < 0.5f)
        {
            fillImage.color = safeColor;
        }
        else if (ratio < 0.8f)
        {
            float scale = 1.0f + Mathf.Sin(Time.time * 10f) * 0.05f;
            fillImage.color = warnColor;
        }
        else
        {
            fillImage.transform.localScale = Vector3.one;
            fillImage.color = dangerColor;
        }
    }
    void UpdateMaxValue()
    {
        slider.maxValue = stackManager.maxStack;
    }
}