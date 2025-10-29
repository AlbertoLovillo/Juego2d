using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Personaje : MonoBehaviour
{
    public Rigidbody2D rb2d;
    public Vector2 mov;
    private float movX;
    private float velocidad = 5;
    public float salto = 5;
    private bool tocarSuelo;
    public LayerMask layerSuelo;
    public float radioEsferaTocarSuelo = 0.1f;
    public Transform comprobarSuelo;
    private Animator animator;
    public AudioClip morir;
    public AudioClip ganar;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void OnMove(InputValue inputMove)
    {
        movX = inputMove.Get<Vector2>().x;
        if (movX != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(movX)*0.5F, 0.5F, 1);
            animator.SetBool("andar", true);
        }
        if (movX == 0) animator.SetBool("andar", false);
    }

    public void OnJump(InputValue inputJump)
    {
        if (tocarSuelo)
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, salto);
        }

    }


    private void FixedUpdate()
    {
        rb2d.linearVelocity = new Vector2(movX * velocidad, rb2d.linearVelocity.y);
        tocarSuelo = Physics2D.OverlapCircle(comprobarSuelo.position, radioEsferaTocarSuelo, layerSuelo);
    }

    private void OnDrawGizmos()
    {
        if (comprobarSuelo != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(comprobarSuelo.position, radioEsferaTocarSuelo);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Suelo") || collision.transform.CompareTag("Enemigo"))
        {
            AudioSource.PlayClipAtPoint(morir, transform.position);
            // transform.position = new Vector3(-15f, -1.8f, 0f);
            StartCoroutine(ReiniciarNivel());
        }

        if (collision.transform.CompareTag("Ganar"))
        {
            AudioSource.PlayClipAtPoint(ganar, transform.position);
            StartCoroutine(Ganar());
        }
    }

    IEnumerator ReiniciarNivel()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
        SceneManager.LoadScene("NivelUnico");
    }

    IEnumerator Ganar()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Final");
    }
}

