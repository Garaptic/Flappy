using UnityEngine;
using UnityEngine.InputSystem;

public class BirdController : MonoBehaviour
{
    Rigidbody2D birdRB;
    public float upForce = 200f;
    bool isAlive = true;
    float tiltAngle;

    [SerializeField] float maxTiltAngle = 30f;
    [SerializeField] float minTiltAngle = -45f;
    [SerializeField] float tiltSmooth = 4f;

    void Start()
    {
        birdRB = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (birdRB.linearVelocity.y > 0)
        {
            tiltAngle = maxTiltAngle;
        }
        else
        {
            tiltAngle = minTiltAngle;
        }

        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0f, 0f, tiltAngle), tiltSmooth * Time.deltaTime);
    }

    void OnJump(InputValue value)
    {
        if (isAlive)
        {
            birdRB.linearVelocity = Vector2.zero;
            birdRB.AddForce(new Vector2(0f, upForce));
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isAlive = false;
        transform.rotation = Quaternion.Euler(0f, 0f, -90f);
        birdRB.linearVelocity = Vector2.zero;
    }
}
