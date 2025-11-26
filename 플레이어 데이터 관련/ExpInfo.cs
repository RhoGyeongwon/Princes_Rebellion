using System;
using UnityEngine;
using DG.Tweening;

public class ExpInfo 
{
    private int current = 0; public int Current { get => current; }
    private int max = 0; public int Max { get => max; }

    public event Action<int, int, int, bool> ModifyCurrent;

    public ExpInfo(int _current, int _max)
    {
        current = _current;
        max = _max;
    }

    public void IncreaseCurrent(int amount, bool isCardSkill)
    {
        int previous = current;
        current = Mathf.Min(current + amount, max);
        ModifyCurrent?.Invoke(previous, amount, max, true);
        if (max == current)
        {
            DOVirtual.DelayedCall(0.5f, () =>
            {
                GameManager.Instance.CheckGameEndOfClassic();
            });
        }
    }

    public void UpgradeMax(int maxValue)
    {
        max = maxValue;
        current = 0;
    }
}