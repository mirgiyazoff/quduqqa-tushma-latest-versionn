using UnityEngine;

public class FinishZone : MonoBehaviour
{
    public GameObject victoryPanel;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Time.timeScale = 0f;
            victoryPanel.SetActive(true);
        }
    }
}
