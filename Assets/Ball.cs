using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 5;
    Rigidbody rb;
        
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Vector3 dir = new Vector3(0, 1, 0) * speed;
        dir = Quaternion.Euler(0, 0, 35 * (Random.Range(0, 1) == 0 ? -1 : 1)) * dir;
        rb.linearVelocity = dir;
    }

    void Update()
    {
        
    }
}
