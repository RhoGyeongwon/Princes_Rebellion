using UnityEngine;

public class PlayerStat
{
    private HpInfo hpStat; public HpInfo HpStat { get => hpStat; }
    private ExpInfo expStat; public ExpInfo ExpStat { get => expStat; }
    private MoveSpeedInfo moveSpeedStat; public MoveSpeedInfo MoveSpeedStat { get => moveSpeedStat; }
    private AttackSpeedInfo attackSpeedStat; public AttackSpeedInfo AttackSpeedStat { get => attackSpeedStat; }
    private AttackPowerInfo attackPowerStat; public AttackPowerInfo AttackPowerStat { get => attackPowerStat; }

    public void Init()
    {
        if (GameManager.Instance.PlayMode == EPlayMode.Classic)
        {
            expStat = new ExpInfo(0, 10);
        }

        hpStat = new HpInfo(100, 100);
        moveSpeedStat = new MoveSpeedInfo(5);
        attackSpeedStat = new AttackSpeedInfo(1f);
        attackPowerStat = new AttackPowerInfo(10);
    }
}
