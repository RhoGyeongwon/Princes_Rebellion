using System;
using UnityEngine;

public enum EUIPanelState
{
    None = 0,
    MainPanel,
    HowToControlPanel,
    CustomizePanel,
    SoundPanel,
    LanguagePanel,
    LoadingPanel,
    PlayPanel,
    GameOver,
    GameWin,
    EndingPanel,
    PausePanel,
    CardPanel,
    ScorePanel
}

public class MainManager : MonoBehaviour
{
    [SerializeField] private MainPanelController mainPanelController;
    [SerializeField] private MainPanelAnimatorManager panelAnimatorManager;
    
    private EUIPanelState currentState = EUIPanelState.None;

    private void Start()
    {
        mainPanelController.InitMainPanelFunction(SetState);
        AudioManager.Instance.StartAllSound();
        bool isEnd = UserInformations.IsEndingStory;
        panelAnimatorManager.Initialize();
        if (false)
        {
            panelAnimatorManager.SwitchToPanel(EUIPanelState.EndingPanel);
            EndingController.SaveAnimationClose(SetState);
            AudioManager.Instance.PlayBGM(playListBGM.Ending);
        }
        else
        {
            panelAnimatorManager.SwitchToPanel(EUIPanelState.MainPanel);
            AudioManager.Instance.PlayBGM(playListBGM.Main);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            switch (currentState)
            {
                case EUIPanelState.HowToControlPanel:
                case EUIPanelState.CustomizePanel:
                case EUIPanelState.SoundPanel:
                case EUIPanelState.LanguagePanel:
                    SetState(EUIPanelState.MainPanel);
                    break;
            }
        }
    }

    public void SetState(EUIPanelState newState)
    {
        if (currentState == newState)
        {
            return;
        }

        panelAnimatorManager.SwitchToPanel(newState);
        currentState = newState;
    }
}
