using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.Collections;

public class CADE_DeathCounter : MonoBehaviour
{
    private TextMeshProUGUI deathText;
    private static int deathCount = 0;
    private static string trackedScene = null;
    public static event Action OnDeathRegistered;
    public AudioSource audioSource;
    public AudioSource bgSource;
    public AudioClip sfxClip;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDeathCount()
    {
        deathCount = 0;
        trackedScene = null;
        OnDeathRegistered = null;
    }

    private void Awake()
    {
        deathText = GetComponent<TextMeshProUGUI>();
        string currentScene = SceneManager.GetActiveScene().name;

        if (trackedScene != currentScene)
        {
            deathCount = 0;
            trackedScene = currentScene;
        }

        UpdateUI();
    }

    private void OnEnable()
    {
        OnDeathRegistered += IncrementDeathCount;
        SceneManager.sceneLoaded += OnSceneLoaded;
        UpdateUI();
    }

    private void OnDisable()
    {
        OnDeathRegistered -= IncrementDeathCount;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public static void RegisterDeath()
    {
        OnDeathRegistered?.Invoke();
    }

    private void IncrementDeathCount() {
        audioSource.PlayOneShot(sfxClip);
        StartCoroutine(deathSound());
        deathCount++;
        UpdateUI();
    }

    IEnumerator deathSound() {
        bgSource.Stop();
        yield return new WaitForSeconds(0.7f);
        bgSource.Play();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (trackedScene != scene.name)
        {
            deathCount = 0;
            trackedScene = scene.name;
        }

        UpdateUI();
    }


    private void UpdateUI()
    {
        if (deathText == null)
            return;

        deathText.text = $"Deaths: {deathCount}";
    }
}
