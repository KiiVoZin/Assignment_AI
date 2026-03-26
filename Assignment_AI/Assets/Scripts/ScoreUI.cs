using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public TMP_Text player1ScoreText;
    public TMP_Text player2ScoreText;

    void Update()
    {
        if (GameManager.Instance == null) return;

        player1ScoreText.text = "P1: " + GameManager.Instance.player1Score.Value;
        player2ScoreText.text = "P2: " + GameManager.Instance.player2Score.Value;
    }
}
