using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// float用イベント
[System.Serializable]
public class FloatEvent : UnityEvent<float> { }

public class StackManager : MonoBehaviour
{
    public float stack = 0f;
    public float maxStack;

    public FloatEvent OnStackChanged;

    public UnityEvent OnChokeStart;
    public UnityEvent OnChokeEnd;

    public bool isChoking = false;
    Coroutine chokeRoutine;

    void Start()
    {
        maxStack =
            UpgradeManager.instance.GetValue(UpgradeType.MaxStack);

        Debug.Log(
            "StackManager: " + gameObject.name +
            " max=" + maxStack
        );
    }

    public void ResetStack()
    {
        stack = 0f;
        if (isChoking)
        {
            isChoking = false;
            OnChokeEnd?.Invoke();
        }

        OnStackChanged?.Invoke(stack);
    }

    public void AddStack(float amount = 1f)
    {
        if (isChoking) return;

        Debug.Log(
        "AddStack 前: stack=" + stack +
        " / amount=" + amount +
        " / max=" + maxStack
    );
        stack += amount;
        OnStackChanged?.Invoke(stack);

        if (stack >= maxStack)
        {
            stack = maxStack;
            isChoking = true;
            Debug.Log("MAX到達");
            OnChokeStart?.Invoke();
            Debug.Log("OnChokeStart終了");
        }

        //OnStackChanged?.Invoke(stack);
        Debug.Log("AddStack終了");
    }

    public void ReduceStack(float amount = 1f)
    {
        if (stack <= 0f) return;

        stack -= amount;

        if (stack < 0f)
            stack = 0f;

        OnStackChanged?.Invoke(stack);

        if (stack < maxStack && isChoking)
        {
            if (chokeRoutine != null)
                StopCoroutine(chokeRoutine);

            isChoking = false;
            OnChokeEnd?.Invoke();
        }
    }

    public void ApplyUpgrade()
    {
        maxStack =
            UpgradeManager.instance.GetValue(
                UpgradeType.MaxStack
            );

        stack = Mathf.Clamp(
            stack,
            0f,
            maxStack
        );

        OnStackChanged?.Invoke(stack);
    }
}