
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    // Reiniciar la escena actual
    public void ReiniciarJuego()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // Volver al menú principal
    public void VolverMenu()
    {
        SceneManager.LoadScene("Juego");
    }

    // Cerrar el juego
    public void SalirJuego()
    {
        Application.Quit();
    }
}

