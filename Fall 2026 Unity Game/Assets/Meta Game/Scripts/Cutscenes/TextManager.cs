using UnityEngine;
using TMPro;
using System.Collections;

public class TextManager : MonoBehaviour
{
    [SerializeField] string[] lines;
    [SerializeField] TextMeshProUGUI textMesh;
    [SerializeField] float textFadeTime;
    [SerializeField] float textWaitTime;
    public int Index { get; private set; } = -1;
    public int Length { get; private set; }

    void Start()
    {
        Length = lines.Length;    
    }

    public void Grow()
    {
        textMesh.GetComponent<SmoothScale>().ChangeScale(Vector3.one * 3, 3f);
    }

    public void Fade()
    {
        StartCoroutine(LerpAlpha(textMesh, 0f, textFadeTime));
    }

    public IEnumerator NextLineSequence()
    {
        Index++;
        yield return StartCoroutine(LerpAlpha(textMesh, 0f, textFadeTime));
        yield return new WaitForSeconds(textWaitTime);
        textMesh.text = lines[Index];
        yield return StartCoroutine(LerpAlpha(textMesh, 255, textFadeTime));
    }

    public static IEnumerator LerpAlpha(TextMeshProUGUI textMesh, float alpha, float time)
    {
        float currTime = 0f;
        Color originalColor = textMesh.color;
        Color newColor = new Color(originalColor.r, originalColor.g, originalColor.b, alpha / 255);
        while (currTime < 1)
        {
            textMesh.color = Color.Lerp(originalColor, newColor, currTime);
            currTime += Time.deltaTime / time;
            yield return new WaitForEndOfFrame();
        }
        textMesh.color = newColor;

    }
}
