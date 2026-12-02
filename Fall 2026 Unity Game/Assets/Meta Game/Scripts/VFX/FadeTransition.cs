using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SmoothColor))]
public class FadeTransition : MonoBehaviour
{
    [SerializeField] float fadeInTime;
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
        yield return new WaitForSeconds(1f);
        GetComponent<SmoothColor>().ChangeAlpha(0, fadeInTime);
    }
}
