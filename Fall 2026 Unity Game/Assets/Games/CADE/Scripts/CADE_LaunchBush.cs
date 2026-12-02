using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class CADE_LaunchBush : MonoBehaviour
{
    public UnityEvent<int> LaunchBushDiscoveryEvent;

    [SerializeField]
    private Rigidbody2D playerRb;

    [SerializeField] 
    private float force;

    private AudioSource auds;

    private bool inBush = false;

    private void Start() {
        auds = GetComponent<AudioSource>();
    }

    public void LaunchPlayer()
    {
        if (inBush)
        {
            auds.Play();
            playerRb.AddForceY(force);
            Debug.Log("Launched");

            LaunchBushDiscoveryEvent.Invoke((int)CADE_SetRulesList.DoubleJumpRules.LaunchBush);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        inBush = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        inBush = false;
    }
}
