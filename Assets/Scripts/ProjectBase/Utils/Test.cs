using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
class TestDictionary : SerializableDictionary<int, int>
{

}

public class Test : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    SerializableDictionary<int, int> test;
    List<int> TEST2;
    private void Start()
    {
        print(test[2]);
    }
}
