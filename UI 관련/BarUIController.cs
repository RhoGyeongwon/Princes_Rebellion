using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class BarUIController : MonoBehaviour
{
    [SerializeField] private EStatType StatType;
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI[] text;
    protected Coroutine _AnimRoutine;

    public void ModifyCurrent(int current, int amount, int max, bool isAdd = false)
    {
        if (_AnimRoutine != null)
        {
            StopCoroutine(_AnimRoutine);
        }

        if (isAdd)
        {
            _AnimRoutine = StartCoroutine(SetAdd(current, amount, max));
        }
        else
        {
            _AnimRoutine = StartCoroutine(SetSubtractHp(current, amount, max));
        }
    }
    IEnumerator SetAdd(int hp, int amount, int max)
    {
        float duration = 0.5f; // 전체 애니메이션 시간
        float elapsed = 0f;

        int start = hp;
        int target = Mathf.Min(max, hp + amount);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            int current = Mathf.RoundToInt(Mathf.Lerp(start, target, t));

            slider.value = current / (float)max;

            foreach (var valueText in text)
            {
                valueText.text = current.ToString() + "/" + max.ToString();
            }

            yield return null;
        }

        // 마지막 보정
        slider.value = target / (float)max;

        foreach (var valueText in text)
        {
            valueText.text = target.ToString() + "/" + max.ToString();
        }
    }

    IEnumerator SetSubtractHp(int hp, int amount, int max)
    {
        float duration = 1f;
        float elapsed = 0f;

        int start = hp;
        int target = Mathf.Max(0, hp - amount); // 감소니까 -로!

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            int current = Mathf.RoundToInt(Mathf.Lerp(start, target, t));

            slider.value = current / (float)max;

            foreach (var valueText in text)
            {
                valueText.text = current.ToString() + "/" + max.ToString();
            }

            yield return null;
        }

        slider.value = target / (float)max;

        foreach (var valueText in text)
        {
            valueText.text = target.ToString() + "/" + max.ToString();
        }
    }
    public void BindStat(PlayerStat stat)
    {
        switch (StatType)
        {
            case EStatType.Hp:
                stat.HpStat.ModifyCurrent += ModifyCurrent;
                ResetUI(stat.HpStat.Current, stat.HpStat.Max);
                break;
            case EStatType.Exp:
                stat.ExpStat.ModifyCurrent += ModifyCurrent;
                ResetUI(stat.ExpStat.Current, stat.ExpStat.Max);
                break;
        }
    }

    private void ResetUI(int current, int max)
    {
        slider.value = current / (float)max;
        foreach (var valueText in text)
        {
            valueText.text = current.ToString() + "/" + max.ToString();
        }
    }
}
