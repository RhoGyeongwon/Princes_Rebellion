using System.Collections.Generic;
using UnityEngine;

public abstract class BasePanelAnimatorManager : MonoBehaviour
{
    [Header("기본패널 애니메이터")]
    [SerializeField] private SoundPanelAnimator soundAnimator;
    [SerializeField] private HowToPanelAnimator howToAnimator;
    [SerializeField] private LanguagePanelAnimator languagePanelAnimator;

    protected EUIPanelState currentState = EUIPanelState.None;
    protected Dictionary<EUIPanelState, IUIPanelAnimator> panelMap;

    public virtual void Initialize()
    {
        currentState = EUIPanelState.None;
        panelMap = new Dictionary<EUIPanelState, IUIPanelAnimator>
        {
            { EUIPanelState.SoundPanel, soundAnimator },
            { EUIPanelState.HowToControlPanel, howToAnimator },
            { EUIPanelState.LanguagePanel, languagePanelAnimator },
        };

        soundAnimator.gameObject.SetActive(false);
        howToAnimator.gameObject.SetActive(false);
        languagePanelAnimator.gameObject.SetActive(false);
    }

    public virtual void SwitchToPanel(EUIPanelState targetState)
    {
        if (currentState != EUIPanelState.None)
        {
            panelMap[currentState].Close();
        }

        currentState = targetState;
        panelMap[currentState].Open();
    }
}
