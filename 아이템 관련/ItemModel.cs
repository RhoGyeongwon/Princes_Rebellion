using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ItemBuffData
{
    public float BuffTime { get; private set; }
    public Coroutine BuffCoroutine { get; private set; }

    public ItemBuffData (float buffTime, Coroutine buffCoroutine)
    {
        this.BuffTime = buffTime;
        this.BuffCoroutine = buffCoroutine;
    }

    public void SetBuffTime(float time)
    {
        BuffTime = time;
    }

    public void SetCoroutine(Coroutine coroutine)
    {
        BuffCoroutine = coroutine;
    }
}

public class ItemModel : MonoBehaviour //현재 플레이어가 가지고 있는 아이템
{
    public List<GameObject> FieldItems { get; private set; } = new List<GameObject>();
    public Dictionary<Item.Type, ItemBuffData> ItemBuffTimes { get; private set; } = new Dictionary<Item.Type, ItemBuffData>()
    {
        { Item.Type.Invincibility, new ItemBuffData(0f, null)},
        { Item.Type.AttackValueItem, new ItemBuffData(0f, null)},
        { Item.Type.AttackSpeedItem, new ItemBuffData(0f, null)},
        { Item.Type.MoveSpeedItem, new ItemBuffData(0f, null)},
        { Item.Type.AbsorbItem, new ItemBuffData(0f, null)}
    };
    public event UnityAction<Item> BuffStart;
    public event UnityAction<Item.Type> BuffEnd;
    public event UnityAction AbsorbTick;
    public void SubscribeToField(GameObject item)
    {
        FieldItems.Add(item);
    }

    public void UnSubscribeToField(GameObject item)
    {
        FieldItems.Remove(item);
    }

    public void StartItemEffect(Item item)
    {
        float time = 0f;
        float duraiton = item.duration;
        Item.Type type = item.type;

        if (!ItemBuffTimes.ContainsKey(type))
        {
            BuffStart?.Invoke(item);
            return;
        }
        if (ItemBuffTimes[type].BuffCoroutine == null)
        {
            BuffStart?.Invoke(item);
            time = duraiton;
        }
        else
        {
            StopCoroutine(ItemBuffTimes[type].BuffCoroutine);
            time = duraiton + ItemBuffTimes[type].BuffTime;
        }

        ItemBuffTimes[type].SetBuffTime(time);
        ItemBuffTimes[type].SetCoroutine(StartCoroutine(ItemEffectRoutine(item)));
    }

    private IEnumerator ItemEffectRoutine(Item item)
    {
        Item.Type type = item.type;
        float duration = ItemBuffTimes[type].BuffTime;
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            if (type == Item.Type.AbsorbItem)
            {
                AbsorbTick?.Invoke();
            }
            yield return null;
        }

        yield return null;
        BuffEnd?.Invoke(type);
        ItemBuffTimes[type].SetBuffTime(0f);
        ItemBuffTimes[type].SetCoroutine(null);
    }
}
