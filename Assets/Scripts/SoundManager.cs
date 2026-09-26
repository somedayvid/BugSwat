using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource mainBGM;
    public AudioSource splatSource;
    private Dictionary<string, AudioClip> nameSoundDict;
    public AudioClip splat;

    void Start()
    {
        nameSoundDict = new Dictionary<string, AudioClip>();
        nameSoundDict.Add("Splat", splat);
    }

    public void Play(string soundName)
    {
        splatSource.PlayOneShot(nameSoundDict[soundName]);
    }

    public void StopMusic()
    {
        mainBGM.Stop();
    }
}
