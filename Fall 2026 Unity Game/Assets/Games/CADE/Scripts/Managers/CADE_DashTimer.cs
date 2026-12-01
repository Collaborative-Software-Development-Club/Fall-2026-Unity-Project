using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class CADE_DashTimer : MonoBehaviour {
    [Tooltip("In seconds")] [SerializeField] private float time;
    
    [SerializeField] private TMP_Text timerText;
    
    [SerializeField] private GameEvent OnDeath;

    public UnityEvent<int> GameTimerDiscovery;

    private float timer;
    private bool discoveredTimer = false;

    private void Start()
    {
        timer = time;
        OnDeath.OnEventRaised += resetTimer;

        GameTimerDiscovery ??= new UnityEvent<int>();
    }

    private void Update() {
        timer -= Time.deltaTime;
        timerText.text = Mathf.Round(timer).ToString();

        if (timer <= 0) {
            OnDeath.Raise();
        }

        if (!discoveredTimer && Mathf.Round(timer) == Mathf.Round(time) - 1)
        {
            discoveredTimer = true;
            GameTimerDiscovery.Invoke((int)CADE_SetRulesList.DashRules.TimeLimit);
        }
    }

    private void resetTimer()
    {
        timer = time;
    }
}
