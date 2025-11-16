using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    public void Restart()
    {
        Time.timeScale = 1f; // O‘yin vaqtini tiklaydi
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Sahifani qayta yuklaydi
    }
}
