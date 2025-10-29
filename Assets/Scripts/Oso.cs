using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Oso : MonoBehaviour
{
    public float velocidad = 2f;
    public float distancia = 2f;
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
