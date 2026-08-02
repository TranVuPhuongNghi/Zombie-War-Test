using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private SoundData[] soundLibrary;

    [SerializeField] private int initialPoolSize = 15;

    private Dictionary<SoundType, SoundData> soundDict;
    private List<AudioSource> sfxPool;
    private AudioSource bgmSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeDictionary();
        InitializePool();
    }

    private void InitializeDictionary()
    {
        soundDict = new Dictionary<SoundType, SoundData>();
        foreach (var sound in soundLibrary)
        {
            if (sound.soundType != SoundType.None && !soundDict.ContainsKey(sound.soundType))
            {
                soundDict.Add(sound.soundType, sound);
            }
        }
    }

    private void InitializePool()
    {
        sfxPool = new List<AudioSource>();
        GameObject poolContainer = new GameObject("[SFX_Pool]");
        poolContainer.transform.SetParent(transform);

        for (int i = 0; i < initialPoolSize; i++)
        {
            AudioSource source = CreateNewAudioSource(poolContainer.transform, $"SFX_Source_{i}");
            sfxPool.Add(source);
        }

        GameObject bgmObj = new GameObject("[BGM_Source]");
        bgmObj.transform.SetParent(transform);
        bgmSource = bgmObj.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
    }

    private AudioSource CreateNewAudioSource(Transform parent, string name)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        AudioSource source = obj.AddComponent<AudioSource>();
        source.playOnAwake = false;
        obj.SetActive(false);
        return source;
    }

    private AudioSource GetAvailableSource()
    {
        for (int i = 0; i < sfxPool.Count; i++)
        {
            if (!sfxPool[i].isPlaying)
            {
                return sfxPool[i];
            }
        }

        AudioSource newSource = CreateNewAudioSource(sfxPool[0].transform.parent, $"SFX_Source_{sfxPool.Count}");
        sfxPool.Add(newSource);
        return newSource;
    }


    public void PlaySFX(SoundType type)
    {
        PlaySFXInternal(type, Vector3.zero, false);
    }

    public void PlaySFX(SoundType type, Vector3 position)
    {
        PlaySFXInternal(type, position, true);
    }

    private void PlaySFXInternal(SoundType type, Vector3 position, bool is3D)
    {
        if (!soundDict.TryGetValue(type, out SoundData sound) || sound.clip == null)
        {
            Debug.LogWarning($"[AudioManager] Chưa gán SoundData hoặc Clip cho loại: {type}");
            return;
        }

        AudioSource source = GetAvailableSource();

        // 3D
        if (is3D && sound.is3D)
        {
            source.transform.position = position;
            source.spatialBlend = sound.spatialBlend;
        }
        else
        {
            source.spatialBlend = 0f; // Force back to 2D
        }

        source.clip = sound.clip;
        source.volume = sound.volume;

        if (sound.randomPitch)
        {
            source.pitch = sound.pitch + Random.Range(-sound.pitchVariance, sound.pitchVariance);
        }
        else
        {
            source.pitch = sound.pitch;
        }

        source.gameObject.SetActive(true);
        source.Play();
    }

    public void PlayBGM(SoundType type)
    {
        if (!soundDict.TryGetValue(type, out SoundData sound) || sound.clip == null) return;

        if (bgmSource.clip == sound.clip && bgmSource.isPlaying) return;  

        bgmSource.clip = sound.clip;
        bgmSource.volume = sound.volume;
        bgmSource.pitch = sound.pitch;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }
}
