using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioTest : MonoBehaviour
{
    private float Timer = 0f;
    public float SePlayTime = 1f;
    // Start is called before the first frame update
    void Start()
    {
        //AudioManager.Instance.PlayBackgroundMusic("001 - Main");
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.time > 3)
        {
            AudioManager.Instance.SetBackgroundMusicVolume(0.5f);
        }
        Timer += Time.deltaTime;
        if(Timer > SePlayTime)
        {
            Timer = 0f;
            AudioManager.Instance.PlaySoundEffect("Airplane");
        }

        if(Time.time > 20)
        {
            SePlayTime = 5000;
        }
    }
}
