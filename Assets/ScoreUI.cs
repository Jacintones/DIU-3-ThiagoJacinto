using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public TMP_Text textoScore;
    public PlayerController player;

    void Update()
    {
        textoScore.text = "Score: " + player.score;
    }
}