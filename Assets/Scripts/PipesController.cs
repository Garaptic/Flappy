using UnityEngine;

public class PipesController : MonoBehaviour
{
    float pipesSpeed = 2f;
    void Start()
    {

    }

    void Update()
    {
        transform.Translate(Vector2.left * pipesSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
    }
}
