using System;
using UnityEngine;

[Serializable]
public class MoveSpeedInfo
{
    private int current = 0; //얘는 서브 스킬에 의해 언제든지 변경될 수 있다. 중요한 건 player는 이 정보를 쓴다는 것!
    private int originCurrent = 0; //원본 값을 저장하는 함수
    public int Current => current;
    public event Action<int, int> OnValueChanged;

    public MoveSpeedInfo(int _current)
    {
        current = _current;
        // UI에 반영 / 애니메이션이 없는 형태로
    }

    public void IncreaseCurrent(int amount, bool isCardSkill)
    {
        if (!isCardSkill) //카드 스킬이 아니면
        {
            originCurrent = current;
            current += amount;

            int startValue = originCurrent;
            int endValue = current;
            OnValueChanged?.Invoke(startValue, endValue);
            //UI에 반영
        }
        else //카드 스킬이면
        {
            if (originCurrent != 0) //만약 서브 스킬이 적용되어있다면
            {
                int startValue = current;
                int Difference = current - originCurrent;
                originCurrent += amount;
                current = originCurrent + Difference;
                int endValue = current;
                OnValueChanged?.Invoke(startValue, endValue);

                //현재 값(초반 current값)에서 후반 current값만큼 올려야한다.
                //높아진 값에서 낮은 값 빼야함
                //UI에 반영
            }
            else //서브 스킬이 적용되어있지 않다면
            {
                int startValue = current;
                current += amount;
                int endValue = current;
                OnValueChanged?.Invoke(startValue, endValue);
                //UIManager.Instance.StatUIDicitionary[EStatType.MoveSpeed].DisplayTextAnimationUI(startValue, endValue);
                //UI에 반영
            }
            //UI에 반영
        }
    }

    public void DecreaseCurrent(int amount = 0) //쿨타임이 끝나면 이 함수를 시행한다.
    {
        int startValue = current;
        int endValue = originCurrent;
        OnValueChanged?.Invoke(startValue, endValue);
        current = originCurrent;
        originCurrent = 0;
        //UI에 반영
    }
}