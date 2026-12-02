using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CADE_DeathZone : MonoBehaviour
{
    [SerializeField] public UnityEvent OnDeath;

    [SerializeField] private bool isWinArea;
    private AudioSource auds;
    [SerializeField] private AudioClip win;
    [SerializeField] private AudioSource bgSource;

    private void Awake()
    {
        OnDeath ??= new UnityEvent();
        auds = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isWinArea) {
            StartCoroutine(delayed(collision));
        } else {
            onDeathFunc(collision);
        }
    }

    private void onDeathFunc(Collider2D collision) {
        if (collision.attachedRigidbody == null)
            return;

        if (!collision.attachedRigidbody.CompareTag("Player"))
            return;

        OnDeath.Invoke();
    }
    IEnumerator delayed(Collider2D collision) {
        bgSource.volume = 0.03f;
        auds.PlayOneShot(win);
        yield return new WaitForSeconds(1.1f);
        onDeathFunc(collision);
    }
}
