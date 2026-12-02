using System.Collections;
using UnityEngine;
using static UnityEngine.InputSystem.InputAction;
using TMPro;

public class TutorialText : MonoBehaviour
{
    TextMeshProUGUI textMesh;
    bool isVanishing = false;

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    public void Vanish(CallbackContext context)
    {
        if (!isVanishing)
        {
            StartCoroutine(VanishSequence());
        }
        
    }


    private void Start()
    {
        if (!GameDatabase.EnteredGame)
        {
            textMesh = GetComponent<TextMeshProUGUI>();
            StartCoroutine(TutorialSequence());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    IEnumerator TutorialSequence()
    {
        yield return new WaitForSeconds(5f);
        StartCoroutine(LerpAlpha(10f,3f));
    }

    IEnumerator VanishSequence()
    {
        isVanishing = true;
        if (textMesh.color.a > 0)
        {
            yield return StartCoroutine(LerpAlpha(0f, 2f));
        }
        gameObject.SetActive(false);
    }

    IEnumerator LerpAlpha(float alpha, float time)
    {
        float currTime = 0f;
        Color originalColor = textMesh.color;
        Color newColor = new Color(originalColor.r, originalColor.g, originalColor.b, alpha/255);
        while (currTime < 1)
        {
            textMesh.color = Color.Lerp(originalColor, newColor, currTime);
            currTime += Time.deltaTime / time;
            yield return new WaitForEndOfFrame();
        }
        textMesh.color = newColor;

    }
}
