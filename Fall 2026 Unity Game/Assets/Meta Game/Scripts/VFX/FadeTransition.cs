using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SFXPlayer))]
[RequireComponent(typeof(SmoothColor))]
public class FadeTransition : MonoBehaviour
{
    [SerializeField][Tooltip("Time until screen beings transitioning")] float fadeDelay;
    [SerializeField][Tooltip("Transition time")] float fadeInTime;
    private SFXPlayer sfx;

    private void Awake()
    {
        sfx = GetComponent<SFXPlayer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        if (GameDatabase.EnteredGame)
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.black;
            StartCoroutine(FadeSequence());
        }   
    }

    IEnumerator FadeSequence()
    {
        sfx.PlayAudioClip("return");
        yield return new WaitForSeconds(fadeDelay);
        GetComponent<SmoothColor>().ChangeAlpha(0, fadeInTime);
    }
}
