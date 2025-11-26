using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class LanguagePanelAnimator : MonoBehaviour, IUIPanelAnimator 
{
    [SerializeField] private List<GameObject> targetObjectList;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private LanguageController languageController;

    Sequence openSequence = null;
    Sequence closeSequence = null;
    const float TOTAL_DELAY_TIME = 0.5f;

    public void Open()
    {
        if (openSequence != null)
        {
            closeSequence.Pause();
            openSequence.Restart();
            return;
        }

        openSequence = DOTween.Sequence().SetAutoKill(false).SetUpdate(true);
        openSequence.AppendCallback(() =>
        {
            this.gameObject.SetActive(true);
            canvasGroup.alpha = 1f;
            languageController.LoadLanguage();
        });

        for (int i = 0; i < targetObjectList.Count; i++)
        {
            RectTransform rt = targetObjectList[i].GetComponent<RectTransform>();
            Vector2 origin = rt.anchoredPosition;

            if (i == targetObjectList.Count - 1)
            {
                // 마지막: 왼쪽 → 오버슈트 오른쪽 → 원래 위치
                rt.anchoredPosition = new Vector2(-240f, origin.y);
                Vector2 overshoot = new Vector2(origin.x - 30f, origin.y);

                const float DELAY_TIME = 0.4f;
                Tween originMove = rt.DOAnchorPos(overshoot, DELAY_TIME).SetEase(Ease.Linear);
                Tween overShootMove = rt.DOAnchorPos(origin, 0.2f).SetEase(Ease.Linear);
                openSequence.Insert(TOTAL_DELAY_TIME + i * 0.05f, originMove);
                openSequence.Insert(TOTAL_DELAY_TIME + DELAY_TIME + i * 0.05f, overShootMove);
            }
            else
            {
                // 아래 → 오버슈트 위 → 제자리
                rt.anchoredPosition = new Vector2(origin.x, -1400f);
                Vector2 overshoot = new Vector2(origin.x, origin.y + 30f);

                const float DELAY_TIME = 0.4f;
                Tween originMove = rt.DOAnchorPos(overshoot, DELAY_TIME).SetEase(Ease.OutCubic);
                Tween overShootMove = rt.DOAnchorPos(origin, 0.2f).SetEase(Ease.InOutSine);
                openSequence.Insert(TOTAL_DELAY_TIME + i * 0.05f, originMove);
                openSequence.Insert(TOTAL_DELAY_TIME + DELAY_TIME + i * 0.05f, overShootMove);
            }
        }
    }

    public void Close()
    {
        if (closeSequence != null)
        {
            openSequence.Pause();
            closeSequence.Restart();
            return;
        }

        closeSequence = DOTween.Sequence().SetAutoKill(false).SetUpdate(true);
        closeSequence.Append(canvasGroup.DOFade(0f, 1f));
        for (int i = 0; i < targetObjectList.Count; i++)
        {
            RectTransform rt = targetObjectList[i].GetComponent<RectTransform>();
            Vector2 origin = rt.anchoredPosition;

            if (i == targetObjectList.Count - 1)
            {
                // 마지막: 오른쪽으로 나감
                Vector2 prePush = new Vector2(origin.x + 30f, origin.y);
                Vector2 overshoot = new Vector2(origin.x - 1000f, origin.y);

                const float DELAY_TIME = 0.3f;
                Tween originMove = rt.DOAnchorPos(prePush, DELAY_TIME).SetEase(Ease.Linear);
                Tween overShootMove = rt.DOAnchorPos(overshoot, 0.5f).SetEase(Ease.Linear);
                closeSequence.Insert(i * 0.05f, originMove);
                closeSequence.Insert(DELAY_TIME + i * 0.05f, overShootMove);
            }
            else
            {
                // 나머지: 아래로 나감
                Vector2 prePush = new Vector2(origin.x, origin.y + 20f);
                Vector2 overshoot = new Vector2(origin.x, origin.y - 1000f);

                const float DELAY_TIME = 0.3f;
                Tween originMove = rt.DOAnchorPos(prePush, DELAY_TIME).SetEase(Ease.OutCubic);
                Tween overShootMove = rt.DOAnchorPos(overshoot, 0.5f).SetEase(Ease.InBack);
                closeSequence.Insert(i * 0.05f, originMove);
                closeSequence.Insert(DELAY_TIME + i * 0.05f, overShootMove);
            }
        }

        closeSequence.AppendCallback(() =>
        {
            this.gameObject.SetActive(false);
        });
    }
}
