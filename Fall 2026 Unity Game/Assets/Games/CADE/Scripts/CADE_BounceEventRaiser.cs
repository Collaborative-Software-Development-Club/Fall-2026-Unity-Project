using UnityEngine;
using UnityEngine.Events;

public class CADE_BounceEventRaiser : MonoBehaviour
{
    public UnityEvent<int> OnBouncyPlatformEventDiscovery;

    private void Start()
    {
        OnBouncyPlatformEventDiscovery ??= new UnityEvent<int>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Player")
        {
            OnBouncyPlatformEventDiscovery.Invoke((int)CADE_SetRulesList.DashRules.BouncyBlue);
        }
        
    }

}
