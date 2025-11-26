using System.Collections;
using UnityEngine;

public class ItemController : MonoBehaviour
{
    [SerializeField] ItemViewController itemView;
    public ItemModel itemModel { get; private set; }
    public PlayerController player { get; private set; }
    private void Awake()
    {
        player = GetComponent<PlayerController>();
        itemModel = GetComponent<ItemModel>();
        itemModel.BuffStart += ActiveItemBuff;
        itemModel.BuffEnd += InActiveItemBuff;
        itemModel.AbsorbTick += ItemAbsorbEffect;
    }

    public void AddItem(Item item)
    {
        itemModel.StartItemEffect(item);
    }

    private void ActiveItemBuff(Item item)
    {
        switch (item.type)
        {
            case Item.Type.BossExpItem_5000:
            case Item.Type.SmallExpItem:
            case Item.Type.SmallExpItem_2:
            case Item.Type.BossExpItem_200:
            case Item.Type.LargeExpItem:
                player.playerStat.ExpStat.IncreaseCurrent(item.value, false);
                break;
            case Item.Type.HPItem:
                player.playerStat.HpStat.IncreaseCurrent(item.value, false);
                break;
            case Item.Type.AttackSpeedItem:
                itemView.DisplayItemSkill(item);
                player.playerStat.AttackSpeedStat.IncreaseCurrent(item.value, false);
                break;
            case Item.Type.MoveSpeedItem:
                itemView.DisplayItemSkill(item);
                player.playerStat.MoveSpeedStat.IncreaseCurrent(item.value, false);
                break;
            case Item.Type.Invincibility:
                itemView.DisplayItemSkill(item);
                player.SetInvincibility(true);
                break;
            case Item.Type.AttackValueItem:
                itemView.DisplayItemSkill(item);
                player.playerStat.AttackPowerStat.IncreaseCurrent(item.value, false);
                break;
            case Item.Type.AbsorbItem:
                itemView.DisplayItemSkill(item);
                break;
            case Item.Type.clothItem:
                LootingUtility.AddClothingItem(item.name);
                break;
        }
    }

    private void InActiveItemBuff(Item.Type type)
    {
        itemView.RemoveItemSkill(type);
        switch (type)
        {
            case Item.Type.AttackSpeedItem:
                player.playerStat.AttackSpeedStat.DecreaseCurrent();
                break;
            case Item.Type.MoveSpeedItem:
                player.playerStat.MoveSpeedStat.DecreaseCurrent();
                break;
            case Item.Type.Invincibility:
                player.SetInvincibility(false);
                break;
            case Item.Type.AttackValueItem:
                player.playerStat.AttackPowerStat.DecreaseCurrent();
                break;
        }
    }

    public void ItemAbsorbEffect()
    {
        foreach (var itemObject in itemModel.FieldItems)
        {
            float speed = 3;
            float distance = (itemObject.transform.position - transform.position).sqrMagnitude;

            // 가까워지면 더 부드럽게, 속도 늘리기
            if (distance < 2f)
            {
                speed = 6f;
            }

            itemObject.transform.position = Vector3.Lerp(
                itemObject.transform.position,
                transform.position,
                speed * Time.deltaTime
            );
        }
    }

    private void OnDestroy()
    {
        if (itemModel != null)
        {
            itemModel.BuffStart -= ActiveItemBuff;
            itemModel.BuffEnd -= InActiveItemBuff;
            itemModel.AbsorbTick -= ItemAbsorbEffect;
        }
    }
}