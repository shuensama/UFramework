using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>,
        ISerializationCallbackReceiver
{
    [Serializable]
    class Pair
    {
        [SerializeField]
        public TKey key;
        [SerializeField]
        public TValue value;

        public Pair(TKey key, TValue value)
        {
            this.key = key;
            this.value = value;
        }
    }

    [SerializeField]
    private List<Pair> pairs = null;

    /// <summary>
    /// 反序列化之后调用 --- 从List中恢复数据
    /// </summary>
    void ISerializationCallbackReceiver.OnAfterDeserialize()
    {
        this.Clear();
        for (int i = 0; i < pairs.Count; i++)
        {
            this[pairs[i].key] = pairs[i].value;
        }
    }

    /// <summary>
    /// 序列化之前调用---将数据保存到List中
    /// </summary>
    void ISerializationCallbackReceiver.OnBeforeSerialize()
    {
        //pairs.Clear();

        //foreach (var item in this)
        //{
        //    pairs.Add(new Pair(item.Key, item.Value)); 
        //}
    }
}
