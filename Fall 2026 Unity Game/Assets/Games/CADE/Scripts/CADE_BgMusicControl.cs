using System;
using System.Collections;
using UnityEngine;

public class CADE_BgMusicControl: MonoBehaviour {
    private AudioSource auds;

    [SerializeField] AudioClip start;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake() {
        auds = GetComponent<AudioSource>();
        auds.volume = 1.0f;
        auds.PlayOneShot(start);
    }

    void Start() {
        StartCoroutine(delayedStart());
    }

    IEnumerator delayedStart() {
        yield return new WaitForSeconds(1.0f);
        auds.volume = 0f;
        auds.Play();
        auds.volume += 0.06f;
        yield return new WaitForSeconds(0.5f);
        auds.volume += 0.06f;
        yield return new WaitForSeconds(0.5f);
        auds.volume += 0.06f;
        yield return new WaitForSeconds(0.5f);
        auds.volume += 0.06f;
        yield return new WaitForSeconds(0.5f);
        auds.volume += 0.06f;
        yield return new WaitForSeconds(0.5f);
    }
}
