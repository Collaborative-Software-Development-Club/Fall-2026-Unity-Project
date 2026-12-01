using System.Collections;
using UnityEngine;

public class SmoothColor : MonoBehaviour
{
    [SerializeField] SpriteRenderer sprite;
    private Color baseColor;

    private void Start()
    {
        baseColor = sprite.color;
    }

    public void ChangeColor(Color color, float time)
    {
        StartCoroutine(LerpColor(color, time));
    }

    IEnumerator LerpColor(Color color, float time)
    {
        float currTime = 0f;
        Color originalColor = sprite.color;
        while (currTime < 1)
        {
            sprite.color = Color.Lerp(originalColor, color, currTime);
            Debug.Log(sprite.color);
            currTime += Time.deltaTime / time;
            yield return new WaitForEndOfFrame();
        }
        sprite.color = color;

    }

    /// <summary>
    /// Smoothly changes sprite's transparency
    /// </summary>
    /// <param name="alpha">alpha in the range of 0-255</param>
    /// <param name="time"></param>
    public void ChangeAlpha(float alpha, float time)
    {
        
        Color transparent = new Color(baseColor.r ,baseColor.g ,baseColor.b, alpha/255);
        StartCoroutine(LerpColor(transparent, time));
    }

    /// <summary>
    /// Restores sprite to baseColor over given time
    /// </summary>
    /// <param name="time"></param>
    public void Restore(float time)
    {
        StartCoroutine(LerpColor(baseColor, time));
    }

    /// <summary>
    /// Change stored base color, if time is >= 0 then sprite color will also be changed.
    /// </summary>
    /// <param name="color"></param>
    public void SetBaseColor(Color color, float time)
    {
        baseColor = color;
        if(time >= 0)
        {
            StartCoroutine(LerpColor(color, time));
        }
    }
}
