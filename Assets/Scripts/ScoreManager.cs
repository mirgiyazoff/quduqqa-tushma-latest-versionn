using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public Transform player;            // Inspector’da ko'rinadi
    public TextMeshProUGUI scoreText;   // Inspector’da ko'rinadi

    private float startX;

    void Start()
    {
        startX = player.position.x;
    }

    void Update()
    {
        float distance = player.position.x - startX;
        int score = Mathf.FloorToInt(distance);

        scoreText.text = "Score: " + score;
    }
}
