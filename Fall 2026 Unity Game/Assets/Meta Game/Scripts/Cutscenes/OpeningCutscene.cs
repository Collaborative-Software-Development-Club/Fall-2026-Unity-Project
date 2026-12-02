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
        player.GetComponent<SmoothColor>().ChangeColor(new Color(1, 1, 1, 0), 0f);
        select.action.performed += HideHintText;
        StartCoroutine(CutsceneSequence());
    }

    IEnumerator CutsceneSequence()
    {
        yield return cutsceneTextManager.NextLineSequence();
        TextManager.LerpAlpha(hint, 10, 2f);
        Debug.Log($"Length: {cutsceneTextManager.Length}");
        while (cutsceneTextManager.Index+1 < cutsceneTextManager.Length)
        {
            Debug.Log($"Index: {cutsceneTextManager.Index}");
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));
            yield return cutsceneTextManager.NextLineSequence();
        }
        cutsceneTextManager.Grow();
        cutsceneTextManager.Fade();
        games.SetActive(true);
        yield return new WaitForSeconds(16.5f);
        player.GetComponent<SmoothColor>().Restore(2f);
        yield return new WaitForSeconds(2f);
        player.GetComponent<PlayerInput>().enabled = true;
        tutorialText.SetActive(true);
    }

    private void HideHintText(CallbackContext ctx)
    {
        hint.text = "";
    }
}
