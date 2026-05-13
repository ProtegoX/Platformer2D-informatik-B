using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public void Die()
    {
        // Option A: Destroy the player GameObject
        //Destroy(gameObject);

        // Option B: Reload the scene (restart level)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        // Option C: Load a Game Over screen
        // SceneManager.LoadScene("GameOver");
    }
}