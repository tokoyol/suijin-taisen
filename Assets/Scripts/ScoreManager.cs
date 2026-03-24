using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text player1Text;
    public Text player2Text;

    private int score1 = 0;
    private int score2 = 0;

    public void AddScore(int player, int points)
    {
        if (player == 1) { score1 += points; player1Text.text = $"P1: {score1}"; }
        else { score2 += points; player2Text.text = $"P2: {score2}"; }
    }
}