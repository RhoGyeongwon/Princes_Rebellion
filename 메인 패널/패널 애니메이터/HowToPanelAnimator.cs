using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class HowToPanelAnimator : MonoBehaviour, IUIPanelAnimator
{
    [SerializeField] private List<GameObject> targetObjectList;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private HowToPanelController howtoPanelController;

    Sequence openSequence = null;
    Sequence closeSequence = null;
    const float DELAY_TIME = 0.5f;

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
            howtoPanelController.LoadControlPanel();
            this.gameObject.SetActive(true);
            canvasGroup.alpha = 1f;
        });

        openSequence.AppendInterval(DELAY_TIME);

        for (int i = 0; i < targetObjectList.Count; i++)
        {
            RectTransform rt = targetObjectList[i].GetComponent<RectTransform>();
            Vector2 origin = rt.anchoredPosition;

            const float APPEND_TIME = 0.4f;
            if (i == targetObjectList.Count - 1)
            {
                // 마지막: 왼쪽 → 오른쪽 → 제자리
                rt.anchoredPosition = new Vector2(-240f, origin.y);
                Vector2 overshoot = new Vector2(origin.x - 30f, origin.y);
                openSequence.Insert(DELAY_TIME + i * 0.05f, rt.DOAnchorPos(overshoot, APPEND_TIME).SetEase(Ease.Linear));
                openSequence.Insert(DELAY_TIME + i * 0.05f + APPEND_TIME, rt.DOAnchorPos(origin, 0.2f).SetEase(Ease.Linear));
            }
            else
            {
                // 나머지: 아래 → 위 → 제자리
                rt.anchoredPosition = new Vector2(origin.x, -1000f);
                Vector2 overshoot = new Vector2(origin.x, origin.y + 30f);
                openSequence.Insert(DELAY_TIME + i * 0.05f, rt.DOAnchorPos(overshoot, APPEND_TIME).SetEase(Ease.OutCubic));
                openSequence.Insert(DELAY_TIME + i * 0.05f + APPEND_TIME, rt.DOAnchorPos(origin, 0.2f).SetEase(Ease.InOutSine));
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
            Sequence seq = DOTween.Sequence().SetAutoKill(false);
            const float APPEND_TIME = 0.3f;
            if (i == targetObjectList.Count - 1)
            {
                // 마지막: 오른쪽 움찔 → 왼쪽 퇴장
                Vector2 prePush = new Vector2(origin.x + 30f, origin.y);
                Vector2 overshoot = new Vector2(origin.x - 1000f, origin.y);

                closeSequence.Insert(i * 0.03f,(rt.DOAnchorPos(prePush, APPEND_TIME).SetEase(Ease.Linear)));
                closeSequence.Insert(i * 0.03f + APPEND_TIME,(rt.DOAnchorPos(overshoot, 0.5f).SetEase(Ease.Linear)));
            }
            else
            {
                // 나머지: 아래로 퇴장
                Vector2 prePush = new Vector2(origin.x, origin.y + 20f);
                Vector2 overshoot = new Vector2(origin.x, origin.y - 1000f);

                closeSequence.Insert(i * 0.03f, (rt.DOAnchorPos(prePush, APPEND_TIME).SetEase(Ease.OutCubic)));
                closeSequence.Insert(i * 0.03f + APPEND_TIME, (rt.DOAnchorPos(overshoot, 0.5f).SetEase(Ease.InBack)));
            }
        }

        closeSequence.AppendCallback(() =>
        {
            this.gameObject.SetActive(false);
        });
    }
}
