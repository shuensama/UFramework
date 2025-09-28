using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolTest2 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        PoolManager.Instance.RegisterGameObjectPool("Bullet", "", null,null,true, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            PoolManager.Instance.Get("Bullet");
    }
}
