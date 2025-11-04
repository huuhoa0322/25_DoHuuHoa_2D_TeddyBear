using UnityEngine;

public class TeddyBear1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // apply impulse force to get teddy bear moving
        const float ImpulseForceRange = 2f;
        const float MinImpulseForce = 8f;
        GetComponent<Rigidbody2D>().AddForce(
        Random.insideUnitCircle * ImpulseForceRange +
        new Vector2(MinImpulseForce, MinImpulseForce),
        ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
