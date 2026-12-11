using System.Collections;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class OpeningCutscene : MonoBehaviour
{
    [SerializeField] InputActionReference select;
    [SerializeField] private TextManager cutsceneTextManager;
    [SerializeField] private TextMeshProUGUI hint;
    [SerializeField] private GameObject games;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject tutorialText;

    private void OnDisable()
    {
        select.action.performed -= HideHintText;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameDatabase.EnteredGame)
        {
            gameObject.SetActive(false);
            return;
        }
        games.SetActive(false);
        player.GetComponent<PlayerInput>().enabled = false;
        select.action.Enable();
        select.action.performed += HideHintText;
        StartCoroutine(CutsceneSequence());
    }

    IEnumerator CutsceneSequence()
    {
        yield return cutsceneTextManager.NextLineSequence();
        TextManager.LerpAlpha(hint, 10, 2f);
        while (cutsceneTextManager.Index+1 < cutsceneTextManager.Length)
        {
            Debug.Log($"Index: {cutsceneTextManager.Index}");
            yield return new WaitUntil(() => select.action.IsPressed());
            yield return cutsceneTextManager.NextLineSequence();
        }
        cutsceneTextManager.Grow();
        cutsceneTextManager.Fade();
        games.SetActive(true);
        yield return new WaitForSeconds(16.5f);
        player.GetComponent<SmoothColor>().SetBaseColor(Color.white, 2f);
        yield return new WaitForSeconds(2f);
        player.GetComponent<PlayerInput>().enabled = true;
        tutorialText.SetActive(true);
    }

    private void HideHintText(CallbackContext ctx)
    {   
        StartCoroutine(TextManager.LerpAlpha(hint, 0f, 2f));
    }
}
