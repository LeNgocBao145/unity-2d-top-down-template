using System.Collections.Generic;
using UnityEngine;

public class SoundEffectLibrary : MonoBehaviour
{
    [SerializeField] private SoundEffectGroup[] soundEffectGroups;
    private Dictionary<string, List<AudioClip>> soundEffectDictionary;

    private void Awake()
    {
        InitializeDictionary();
    }

    private void InitializeDictionary()
    {
        soundEffectDictionary = new Dictionary<string, List<AudioClip>>();
        foreach (SoundEffectGroup group in soundEffectGroups)
        {
            soundEffectDictionary[group.name] = group.clips;
        }
    }

    public AudioClip GetRandomClip(string name)
    {
        if (soundEffectDictionary.ContainsKey(name))
        {
            List<AudioClip> clips = soundEffectDictionary[name];
            if (clips.Count > 0)
            {
                int randomIndex = Random.Range(0, clips.Count);
                return clips[randomIndex];
            }
        }
        return null;
    }
}
[System.Serializable]
public struct SoundEffectGroup
{
    public string name;
    public List<AudioClip> clips;
}