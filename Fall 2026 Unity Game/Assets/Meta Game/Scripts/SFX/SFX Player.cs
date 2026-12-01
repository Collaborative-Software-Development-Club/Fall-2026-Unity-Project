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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private Dictionary<string,AudioClip> ConstructDict()
    {
        var dict = new Dictionary<string, AudioClip>();
        foreach (var name in  audioNames)
        {
            foreach (var audioClip in audioClips)
            {
                dict[name] = audioClip;
            }
        }
        return dict;
    }

    public void PlayAudioClip(string name, float volume)
    {
        Debug.Log(audioDict);
        Debug.Log(audioSource);
        audioSource.PlayOneShot(audioDict[name], volume);
    }

    public void PlayAudioClip(string name)
    {
        PlayAudioClip(name, 1.0f);
    }
}
