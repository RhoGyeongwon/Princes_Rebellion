using DG.Tweening;
using TMPro;
using UnityEngine;

[System.Serializable]
public class StatUITextGroup : MonoBehaviour
{
    [SerializeField] private EStatType StatType;
    [SerializeField] private TextMeshProUGUI[] textInfo;
    [SerializeField] private TextMeshProUGUI[] textValue;

    private int realTargetCurrent = 0;
    Sequence sequence = null;
    public void DisplayTextAnimationUI(int origintCurrent, int targetCurrent)
    {
        realTargetCurrent = targetCurrent;
        if (sequence == null)
        {
            sequence = DOTween.Sequence().SetAutoKill(false);
            foreach (var valueText in textValue)
            {
                RectTransform rt = valueText.GetComponent<RectTransform>();

                Vector2 originPos = rt.anchoredPosition;
                float originalAlpha = valueText.color.a;

                // 위로 올라가며 사라짐
                sequence.Insert(0, rt.DOAnchorPos(originPos + new Vector2(0, 10f), 0.2f));
                sequence.Insert(0.2f, valueText.DOFade(0f, 0.2f));
                sequence.InsertCallback(0.4f, () =>
                {
                    valueText.text = realTargetCurrent.ToString(); //여기는 이전값인 15로 나옴
                });

                //// 아래로 순간 이동 후 위로 복귀 + 알파 회복
                sequence.Insert(0.4f, rt.DOAnchorPos(originPos + new Vector2(0, -10f), 0.2f));
                sequence.Insert(0.6f, rt.DOAnchorPos(originPos, 0.2f));
                sequence.Insert(0.6f, valueText.DOFade(1f, 0.2f));
            }

            return;
        }

        sequence.Pause();
        sequence.Restart();
    }
   
    public void TextChangeLanguage(EStatType StatType)
    {
        string language = UserInformations.LanguageSelect;
        string textDescription = string.Empty;

        switch (language)
        {
            case "한국어":
                switch (StatType)
                {
                    case EStatType.MoveSpeed:
                        textDescription = "이동속도";
                        break;
                    case EStatType.AttackSpeed:
                        textDescription = "공격속도";
                        break;
                    case EStatType.AttackPower:
                        textDescription = "공격력";
                        break;
                }
                break;
            case "English":
                switch (StatType)
                {
                    case EStatType.MoveSpeed:
                        textDescription = "Move\nSpeed";
                        break;
                    case EStatType.AttackSpeed:
                        textDescription = "Attack\nSpeed";
                        break;
                    case EStatType.AttackPower:
                        textDescription = "Attack\nPower";
                        break;
                }
                break;
        }

        foreach (var text in textInfo)
        {
            text.text = textDescription;
        }
    }

    public void BindStat(PlayerStat stat)
    {
        switch (StatType)
        {
            case EStatType.MoveSpeed:
                stat.MoveSpeedStat.OnValueChanged += DisplayTextAnimationUI;
                ResetUI(stat.MoveSpeedStat.Current);
                break;
            case EStatType.AttackSpeed:
                stat.AttackSpeedStat.OnValueChanged += DisplayTextAnimationUI;
                ResetUI(stat.AttackSpeedStat.Current, true);
                break;
            case EStatType.AttackPower:
                stat.AttackPowerStat.OnValueChanged += DisplayTextAnimationUI;
                ResetUI(stat.AttackPowerStat.Current);
                break;
        }
    }

    private void ResetUI(float current, bool isFloat = false)
    {
        if (isFloat)
        {
            current *= 10;
        }

        foreach (var text in textValue)
        {
            text.text = current.ToString();
        }
    }
}
