using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CarController2D : MonoBehaviour
{
    [Header("Speed")]
    public float acceleration = 7f;
    public float maxForwardSpeed = 4f;
    public float maxReverseSpeed = 2.5f;

    [Header("Steering")]
    public float steering = 130f;      // graus/segundo
    public float minSpeedToSteer = 0.15f;

    [Header("Grip")]
    public float lateralFriction = 8f; // quanto remove derrapagem lateral

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float v = Input.GetAxisRaw("Vertical");   // W/S
        float h = Input.GetAxisRaw("Horizontal"); // A/D

        // aceleração na direção "frente" do carro (transform.up)
        Vector2 forward = transform.up;
        rb.AddForce(forward * v * acceleration, ForceMode2D.Force);

        // limitar velocidade diferente pra frente e ré
        float forwardSpeed = Vector2.Dot(rb.linearVelocity, forward);
        float max = forwardSpeed >= 0 ? maxForwardSpeed : maxReverseSpeed;

        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, max);

        // remove derrapagem lateral (deixa dirigir mais "carro")
        Vector2 right = transform.right;
        float lateral = Vector2.Dot(rb.linearVelocity, right);
        rb.linearVelocity -= right * lateral * Mathf.Clamp01(lateralFriction * Time.fixedDeltaTime);

        // esterço só se estiver se movendo
        if (rb.linearVelocity.magnitude > minSpeedToSteer)
        {
            float dir = Mathf.Sign(forwardSpeed); // frente ou ré
            rb.rotation -= h * steering * Time.fixedDeltaTime * dir;
        }
    }
}