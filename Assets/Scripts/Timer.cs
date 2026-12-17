using UnityEngine;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public float remaining = 0f;
    public UnityEvent<float> OnTimerTick; // Žc‚èŽžŠÔ’Ê’m
    public Text displayTimerText;

    bool running = false;

    public void StartTimer(float seconds)
    {
        remaining = seconds;
        running = true;
    }

    void Update()
    {
        if (!running) return;
        remaining -= Time.deltaTime;
        displayTimerText.text = remaining.ToString("F1");
        if (remaining < 0) remaining = 0;
        OnTimerTick?.Invoke(remaining);
        if (remaining <= 0) running = false;
    }

    public bool IsTimeUp()
    {
        return remaining <= 0f && !running;
    }
}