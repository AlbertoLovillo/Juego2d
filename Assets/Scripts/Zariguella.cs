using UnityEngine;

public class Zariguella : MonoBehaviour
{
    public float velocidad = 4f;
    public float distancia = 5f;
    private Vector3 puntoInicial;
    private bool movimientoDerecha = true;

    void Start()
    {
        puntoInicial = transform.position;
    }

    void Update()
    {
        if (movimientoDerecha)
        {
            transform.position += Vector3.right * velocidad * Time.deltaTime;

            if (transform.position.x >= puntoInicial.x + distancia)
            {
                movimientoDerecha = false;
                Girar();
            }
        }
        else
        {
            transform.position += Vector3.left * velocidad * Time.deltaTime;

            if (transform.position.x <= puntoInicial.x - distancia)
            {
                movimientoDerecha = true;
                Girar();
            }
        }
    }

    void Girar()
    {
        Vector3 escala = transform.localScale;
        escala.x *= -1;
        transform.localScale = escala;
    }
}
