using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource mainBGM;
    public AudioSource discordantBGM;
    public AudioSource soundEffectPlayer;
    private Dictionary<string, AudioClip> nameSoundDict;
    public AudioClip splat;
    public AudioClip gulp;
    public float volume = 0.1f;

    void Start()
    {
        nameSoundDict = new Dictionary<string, AudioClip>();
        nameSoundDict.Add("Splat", splat);
        nameSoundDict.Add("Gulp", gulp);
        mainBGM.volume = volume;
        discordantBGM.volume = 0;
    }

    public void Play(string soundName)
    {
        soundEffectPlayer.PlayOneShot(nameSoundDict[soundName]);
    }

    public void ToAlt()
    {
        mainBGM.volume = 0;
        discordantBGM.volume = volume;
    }

    public void ToMain()
    {
        mainBGM.volume = volume;
        discordantBGM.volume = 0;
    }

    public void StopMusic()
    {
        mainBGM.Stop();
        discordantBGM.Stop();
    }
}
