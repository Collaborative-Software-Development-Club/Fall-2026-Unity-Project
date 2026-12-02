using UnityEngine;

public class CADE_ToggleButton : MonoBehaviour
{
    public GameObject object1;
    private AudioSource audioSource;
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private AudioClip pause;
    [SerializeField] private AudioClip resume;
    
    [SerializeField] private AudioSource bgmAudioSource;

    [SerializeField] private bool isPauseScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isPauseScreen && Input.GetKeyDown(KeyCode.Escape)) OnAndOff();
    }

    private void OnDestroy()
    {
        if (isPauseScreen)
        {
            Time.timeScale = 1f;
        }
    }

    public void OnAndOff() {
        if (!isPauseScreen) audioSource.PlayOneShot(audioClip);
        if (!object1.activeInHierarchy)
        {
            if (isPauseScreen) { 
                audioSource.PlayOneShot(pause);
                Time.timeScale = 0f;
            }
            bgmAudioSource.volume = 0.03f;
            object1.SetActive(true);
        }
        else
        {
            if (isPauseScreen)
            {
                audioSource.PlayOneShot(resume);
                Time.timeScale = 1f;
            }
            bgmAudioSource.volume = 0.3f;
            object1.SetActive(false);
        }
    }
}
