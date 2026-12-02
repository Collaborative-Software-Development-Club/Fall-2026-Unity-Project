using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SFXPlayer))]
public class GameNode : MonoBehaviour
{
    [SerializeField] Canvas gameDisplay;
    [SerializeField] Image thumbnailImage;
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] float pullStrength = 500f;
    private GameObject fade;
    [SerializeField] float fadeOutTime = 2f;
    private SFXPlayer sfx;
    private string sceneToLoad;
    private Color color;

    private void Awake()
    {
        sfx = GetComponent<SFXPlayer>();
    }

    private void Start()
    {
        fade = GameObject.FindGameObjectWithTag("Fade");
        if(GameDatabase.EnteredGame)
        {
            gameObject.transform.localScale = Vector3.one;
        }
    }
    private void LoadScene(GameObject player)
    {
        if (sceneToLoad == null)
            return;
        
        StartCoroutine(LoadSceneSequence(player));
    }

    IEnumerator LoadSceneSequence(GameObject player)
    {
        GameDatabase.EnteredGame = true;
        sfx.PlayAudioClip("enter");
        player.GetComponent<PlayerInput>().enabled = false;
        fade.GetComponent<SmoothColor>().SetBaseColor(new Color(color.r, color.g, color.b, 0), 0f);
        fade.GetComponent<SmoothColor>().ChangeAlpha(255,fadeOutTime);
        yield return new WaitForSeconds(fadeOutTime);
        SceneManager.LoadScene(sceneToLoad);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        gameDisplay.gameObject.GetComponent<SmoothScale>().ChangeScale(Vector3.one, 0.5f);
        if(collision.CompareTag("Player"))
        {
            collision.GetComponent<MetaPlayerMovement>().Selected.AddListener(LoadScene);
            float hoverFade = 5f;
            collision.GetComponent<SmoothColor>().ChangeAlpha(hoverFade,1);
            sfx.PlayAudioClip("hover",0.5f);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Rigidbody2D crb = collision.attachedRigidbody;
            crb.AddForce((transform.position - crb.transform.position) * Time.fixedDeltaTime * pullStrength);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        gameDisplay.gameObject.GetComponent<SmoothScale>().ChangeScale(Vector3.zero, 0.5f);
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<MetaPlayerMovement>().Selected.RemoveAllListeners();
            collision.GetComponent<SmoothColor>().Restore(1f);
            sfx.PlayAudioClip("unhover");
        }
    }

    public void Setup(GameEntry entry)
    {
        thumbnailImage.sprite = entry.thumbnail;
        titleText.text = entry.displayName;
        sceneToLoad = entry.sceneName;
        color = entry.color;
    }
}
