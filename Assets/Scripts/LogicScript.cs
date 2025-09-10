using UnityEngine;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public int gameScore;
    public Text text;

    [ContextMenu("increase score")]
    public void scoreAdd(int score)
    {
        gameScore += score;
        text.text = "Score: " + gameScore.ToString();
    }
}
