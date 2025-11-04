using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed = 5f;

    void Start()
    {
        
    }

    void Update()
    {
        // Get input
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        gameObject.transform.position = new Vector2(
            transform.position.x + (h * speed * Time.deltaTime), 
            transform.position.y + (v * speed * Time.deltaTime)
        );
    }
}
