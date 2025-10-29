using UnityEngine;

public class Cereza : MonoBehaviour
{
    public AudioClip comer;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Personaje"))
        {
            AudioSource.PlayClipAtPoint(comer, transform.position);
            FindObjectOfType<GameManager>().SumaPuntos();
            Destroy(gameObject);
        }
    }
}
