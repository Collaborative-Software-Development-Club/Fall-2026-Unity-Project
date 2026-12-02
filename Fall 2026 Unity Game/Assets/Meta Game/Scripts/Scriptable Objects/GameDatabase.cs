using UnityEngine;

[CreateAssetMenu(fileName = "GameDatabase", menuName = "MiniGame/Game Database")]
public class GameDatabase : ScriptableObject
{
    public GameEntry[] games;
    public static int GamesBeat { get; private set; } = 0;
    public static bool EnteredGame { get; set; } = false; 

    public static void BeatGame()
    {
        GamesBeat++;
    }

    /// <summary>
    /// For debug use only
    /// </summary>
    /// <param name="newVal"></param>
    public static void SetBeaten(int newVal)
    {
        GamesBeat = newVal;
    }
}
