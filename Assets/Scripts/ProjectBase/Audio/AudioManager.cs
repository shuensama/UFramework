using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : SingletonBase<AudioManager>
{
    
    private AudioSource backgroundMusicSource;
    private MonoComponentPool<AudioSource> soundEffectSourcePool;

    // List维护所有正在播放的AudioSource
    private List<AudioSource> activatedSoundEffectSources;


    private float backgroundMusicVolume = 1.0f;
    private float soundEffectVolume = 1.0f;
    private bool isSoundEffectLoaded;
    public AudioManager() 
    {
        GameObject audioManager = new GameObject("AudioManager");
        GameObject.DontDestroyOnLoad(audioManager);

        backgroundMusicSource = audioManager.AddComponent<AudioSource>();
        activatedSoundEffectSources = new List<AudioSource>();
        soundEffectSourcePool = new MonoComponentPool<AudioSource>("AudioManager", audioManager, OnSoundEffectSourceGet, OnSoundEffectSourceReleased);

        
        MonoManager.Instance.AddUpdateListener(OnUpdate);
        
    }

    private void OnUpdate()
    {
        //存在异步加载的同步问题：可能clip没加载上就释放了
        if (isSoundEffectLoaded)
        {
            for (int i = 0; i < activatedSoundEffectSources.Count; i++)
            {
                if (!activatedSoundEffectSources[i].isPlaying)
                {
                    soundEffectSourcePool.Release(activatedSoundEffectSources[i]);
                }
            }
        }
       
    }
    private void OnSoundEffectSourceGet(AudioSource soundEffectSource)
    {
        activatedSoundEffectSources.Add(soundEffectSource);
    }

    private void OnSoundEffectSourceReleased(AudioSource soundEffectSource)
    {
        activatedSoundEffectSources.Remove(soundEffectSource);
    }
    public void PlayBackgroundMusic(string musicName,bool isLoop = true)
    {
        ResourceManager.Instance.LoadAsync<AudioClip>("Audio/Bgm/" + musicName, (musicClip) => 
        {
            backgroundMusicSource.clip = musicClip;
            backgroundMusicSource.volume = backgroundMusicVolume;
            backgroundMusicSource.loop = isLoop;
            backgroundMusicSource.Play();
        });
    }
    public void SetBackgroundMusicVolume(float backgroundMusicVolume)
    {
        this.backgroundMusicVolume = backgroundMusicVolume;
        backgroundMusicSource.volume = backgroundMusicVolume;
    }

    public void SetSoundEffectVolume(float soundEffectVolume)
    {
        this.soundEffectVolume = soundEffectVolume;
        for (int i = 0; i < activatedSoundEffectSources.Count; i++)
            activatedSoundEffectSources[i].volume = soundEffectVolume;
    }
    public void StopBackgroundMusic() 
    {
        backgroundMusicSource.Stop();
    }

    public void PauseBackgroundMusic()
    {
        backgroundMusicSource.Pause();
    }


    public void PlaySoundEffect(string soundEffectName,bool isLoop = false)
    {
        AudioSource audioSource = soundEffectSourcePool.Get();
        isSoundEffectLoaded = false;
        //存在异步加载的同步问题：可能clip没加载上就释放了
        ResourceManager.Instance.LoadAsync<AudioClip>("Audio/Se/" + soundEffectName, (soundEffectClip) =>
        {
            audioSource.clip = soundEffectClip;
            audioSource.volume = soundEffectVolume;
            audioSource.loop = isLoop;
            audioSource.Play();
            isSoundEffectLoaded = true;

        });
    }

    public void StopAllSoundEffect()
    {

    }

}
