using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static int score { get; private set; } = 0;
    public static int lives { get; private set; } = 3;
    public static int[] totalBricks = new int[] { 0, 32, 25 };

    // Método para actualizar la puntuación
    public static void UpdateScore(int points)
    {
        score += points;
    }

    public static void Updatelives()
    {
        lives--;
    }

    public static void ResetGame()
    {
        score = 0;

        lives = 3;

        SceneManager.LoadScene(0);
    }

}
