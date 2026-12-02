using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(SFXPlayer))]
public class GameNode : MonoBehaviour
{
    [SerializeField] Canvas gameDisplay;
    [SerializeField] Image thumbnailImage;
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] float pullStrength = 500f;
    private SFXPlayer sfx;
    private string sceneToLoad;

    private void Awake()
    {
        sfx = GetComponent<SFXPlayer>();
    }

    private void LoadScene()
    {
        if (sceneToLoad == null)
            return;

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
            sfx.PlayAudioClip("leave", 1f);
        }
    }

    public void Setup(GameEntry entry)
    {
        thumbnailImage.sprite = entry.thumbnail;
        titleText.text = entry.displayName;
        sceneToLoad = entry.sceneName;
    }
}
