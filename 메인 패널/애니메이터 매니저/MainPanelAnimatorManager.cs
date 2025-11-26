using UnityEngine;

public class MainPanelAnimatorManager : BasePanelAnimatorManager
{
    [Header("메인패널 애니메이터")]
    [SerializeField] private MainPanelAnimator mainAnimator;
    [SerializeField] private LoadingPanelAnimator loadingPanelAnimator;
    [SerializeField] private EndingPanelAnimator endingPanelAnimator;
    [SerializeField] private CustomizePanelAnimator customizeAnimator;

    public override void Initialize()
    {
        base.Initialize();
        panelMap.Add(EUIPanelState.MainPanel, mainAnimator);
        panelMap.Add(EUIPanelState.CustomizePanel, customizeAnimator);
        panelMap.Add(EUIPanelState.LoadingPanel, loadingPanelAnimator);
        panelMap.Add(EUIPanelState.EndingPanel, endingPanelAnimator);

        mainAnimator.gameObject.SetActive(false);
        customizeAnimator.gameObject.SetActive(false);
        loadingPanelAnimator.gameObject.SetActive(false);
        endingPanelAnimator.gameObject.SetActive(false);
    }
}
