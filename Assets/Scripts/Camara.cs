using UnityEngine;

public class Camara : MonoBehaviour
{
    public Transform target;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void LateUpdate()
    {
        transform.position = new Vector3(target.position.x, target.position.y, -1);
    }
}
