using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(AudioSource))]
public class SFXPlayer : MonoBehaviour
{
    [SerializeField] private List<string> audioNames;
    [SerializeField] private List<AudioClip> audioClips;
    private Dictionary<string, AudioClip> audioDict;

    private AudioSource audioSource;

    private void Awake()
    {
        audioDict = ConstructDict();
        audioSource = GetComponent<AudioSource>();
    }

    private Dictionary<string,AudioClip> ConstructDict()
    {
        var dict = new Dictionary<string, AudioClip>();
        for(int i = 0; i  < audioNames.Count; i++)
        {
            dict[audioNames[i]] = audioClips[i];
        }
        return dict;
    }

    public void PlayAudioClip(string name, float volume)
    {
        if(!audioDict.ContainsKey(name))
        {
            Debug.LogError($"Invalid string {name} passed in PlayAudioClip for game object {gameObject.name}");
            return;
        }
        audioSource.PlayOneShot(audioDict[name], volume);
    }

    public void PlayAudioClip(string name)
    {
        PlayAudioClip(name, 1.0f);
    }
}
