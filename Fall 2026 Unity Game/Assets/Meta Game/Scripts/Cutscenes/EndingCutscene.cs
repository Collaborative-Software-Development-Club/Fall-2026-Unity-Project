using UnityEngine;

public class EndingCutscene : MonoBehaviour
{
    [SerializeField] GameObject win;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(GameDatabase.GamesBeat == 2)
        {
            win.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
