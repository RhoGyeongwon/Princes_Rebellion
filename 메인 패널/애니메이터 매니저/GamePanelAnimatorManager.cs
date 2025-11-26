using UnityEngine;

public class GamePanelAnimatorManager : BasePanelAnimatorManager
{
    [Header("게임패널 애니메이터")]
    [SerializeField] private PlayPanelAnimator playAnimator;
    [SerializeField] private PausePanelAnimator pauseAnimator;
    [SerializeField] private CardPanelAnimator cardPanelAnimator;
    [SerializeField] private ScoreAnimator scoreAnimator;

    public override void Initialize()
    {
        base.Initialize();
        panelMap.Add(EUIPanelState.PlayPanel, playAnimator);
        panelMap.Add(EUIPanelState.PausePanel, pauseAnimator);
        panelMap.Add(EUIPanelState.CardPanel, cardPanelAnimator);
        panelMap.Add(EUIPanelState.ScorePanel, scoreAnimator);

        playAnimator.gameObject.SetActive(false);
        pauseAnimator.gameObject.SetActive(false);
        cardPanelAnimator.gameObject.SetActive(false);
        scoreAnimator.gameObject.SetActive(false);
    }
}
