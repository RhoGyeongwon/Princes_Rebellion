using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemViewController : MonoBehaviour
{
    [SerializeField] private Transform itemSkillUIParentTransform;
    [SerializeField] private GameObject itemSkillIPrefab;
    [SerializeField] private int skillPoolSize = 5;
    [SerializeField] private float skillIconSpacing = 70f;
    [SerializeField] private float reArrangeDuration = 0.3f;

    private Dictionary<Item.Type, GameObject> myItemSkills;
    private Queue<GameObject> skillUIObjectpool = new Queue<GameObject>();
    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        myItemSkills = new Dictionary<Item.Type, GameObject>();
        for (int i = 0; i < skillPoolSize; i++)
        {
            var subskill = Instantiate(itemSkillIPrefab, itemSkillUIParentTransform);
            subskill.SetActive(false);
            skillUIObjectpool.Enqueue(subskill);
        }
    }

    public void DisplayItemSkill(Item item)
    {
        GameObject itemskillUI = skillUIObjectpool.Dequeue();
        itemskillUI.SetActive(true);
        Image itemSkillUIObject = itemskillUI.transform.GetChild(0).GetComponent<Image>(); // 오브젝트 이미지

        itemskillUI.GetComponent<Image>().color = item.color;
        itemSkillUIObject.sprite = item.itemImage;
        
        myItemSkills.TryAdd(item.type, itemskillUI);
        RearrangeItemSkillUIList();
    }

    public void RemoveItemSkill(Item.Type type)
    {
        GameObject gameObjectData = myItemSkills[type];
        gameObjectData.SetActive(false);
        skillUIObjectpool.Enqueue(gameObjectData);
        myItemSkills.Remove(type);

        RearrangeItemSkillUIList();
    }
                                                                                                                                                                                  
    private void RearrangeItemSkillUIList()
    {
        int numIndex = 0;
        foreach (var item in myItemSkills)
        {
            GameObject targetUIObject = item.Value;
            RectTransform rectTransform = targetUIObject.GetComponent<RectTransform>();

            float targetRect = skillIconSpacing * numIndex;
            rectTransform.DOAnchorPosX(targetRect, reArrangeDuration);
            numIndex++;
        }
    }
}
