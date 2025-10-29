using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public TMP_Text textoPuntos;
    private int puntos;
    private int totalCerezas;

    void Start()
    {
        puntos = 0;
        textoPuntos.text = puntos.ToString();
        totalCerezas = transform.childCount;
    }

    void Update()
    {
        if (puntos >= totalCerezas)
        {
        }
    }

    public void SumaPuntos()
    {
        puntos++;
        textoPuntos.text = puntos.ToString();
    }
}
