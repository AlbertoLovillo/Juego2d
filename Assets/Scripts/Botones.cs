using UnityEngine;
using UnityEngine.SceneManagement;

public class Botones : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("NivelUnico");
    }

    public void Salir()
    {
        Application.Quit();
        UnityEditor.EditorApplication.isPlaying = false;
    }

    public void Creditos()
    {
        SceneManager.LoadScene("Creditos");
    }
}

