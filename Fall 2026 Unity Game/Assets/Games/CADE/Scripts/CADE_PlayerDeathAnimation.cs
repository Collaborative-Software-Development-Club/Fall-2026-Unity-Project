using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class CADE_PlayerDeathSequence : MonoBehaviour
{
    [SerializeField]
    private CADE_PlayerMovement controller;

    [SerializeField]
    private Animator animator;

    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    private Sprite DeathSprite;

    [SerializeField] 
    private GameEvent OnLose;

    [SerializeField]
    private float DeathLength = 0.5f;

    private Vector3 PlayerSpawnPosition;

    // Update is called once per frame

    private void OnEnable()
    {
        OnLose.OnEventRaised += HandleDeath;
    }

    private void OnDisable()
    {
        OnLose.OnEventRaised -= HandleDeath;
    }

    private void Start()
    {
        PlayerSpawnPosition = gameObject.transform.position;
    }

    private void ReturnToStart()
    {
        gameObject.transform.SetPositionAndRotation(PlayerSpawnPosition, new Quaternion());
        rb.linearVelocity = Vector2.zero;
    }

    void HandleDeath()
    {
        StartCoroutine(Die());
    }

    IEnumerator Die()
    {
        animator.SetBool("isDead", true);

        controller.enabled = false;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;

        yield return new WaitForSeconds(DeathLength);

        rb.constraints = RigidbodyConstraints2D.None;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        animator.SetBool("isDead", false);
        controller.enabled = true;

        ReturnToStart();
    }
}
