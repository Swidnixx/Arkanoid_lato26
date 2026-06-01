using UnityEngine;

public class Paddle : MonoBehaviour
{
    public float speed = 1;

    void Update()
    {
        float inputX = Input.GetAxis("Horizontal");
        transform.position += new Vector3(inputX , 0, 0) * Time.deltaTime *speed;
    }
}
