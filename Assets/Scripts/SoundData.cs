using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SoundData 
{
    public SoundType soundType;

    public AudioClip clip;

    public float volume = 1f;
    public float pitch = 1f;

    public bool is3D = false;
    public float spatialBlend = 1f;

    public bool randomPitch = false;
    public float pitchVariance = 0.1f;
}

public enum SoundType
{
    None,

    BGM_MainTheme,
    BGM_Battle,

    Player_Footstep,
    Player_GunSwap,
    Player_Hurt,
    Player_Death,

    Weapon_Shoot,

    Enemy_Hurt,
    Enemy_Death
}
