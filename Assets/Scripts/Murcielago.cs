using UnityEngine;

public class Murcielago : MonoBehaviour
{
    public float velocidad = 2f;
    public float distancia = 4f;
    private Vector3 puntoInicial;
    private bool movimientoArriba = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puntoInicial = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (movimientoArriba)
        {
            transform.position += Vector3.up * velocidad * Time.deltaTime;

            if (transform.position.y >= puntoInicial.y + distancia)
            {
                movimientoArriba = false;
            }
        }
        else
        {
            transform.position += Vector3.down * velocidad * Time.deltaTime;

            if (transform.position.y <= puntoInicial.y - distancia)
            {
                movimientoArriba = true;
            }
        }
    }
}
