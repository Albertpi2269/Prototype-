using UnityEngine;

public class PillarSwing : MonoBehaviour
{
    public float swingSpeed = 2f;       // Natural swing speed
    public float swingAngle = 15f;      // Maximum swing angle
    public float dampingSpeed = 1f;     // How fast swing slows when player leaves
    public float gyroStabilizePower = 5f; // How strongly gyro stabilizes the pillar

    private bool isPlayerOn = false;
    private float currentSwing = 0f;

    void Start()
    {
        if (SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
        }
    }

    void Update()
    {
        // Natural pendulum swing
        if (isPlayerOn)
        {
            currentSwing = Mathf.Sin(Time.time * swingSpeed) * swingAngle;
        }
        else
        {
            // Slowly return to 0 when no player
            currentSwing = Mathf.Lerp(currentSwing, 0f, Time.deltaTime * dampingSpeed);
        }

        // Gyro input to stabilize or adjust the swing
        if (isPlayerOn && SystemInfo.supportsGyroscope)
        {
            float tiltX = Input.gyro.rotationRateUnbiased.x;
            // Subtract from swing to stabilize
            currentSwing -= tiltX * gyroStabilizePower;
        }

        // Apply rotation
        transform.localRotation = Quaternion.Euler(currentSwing, 0f, 0f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerOn = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerOn = false;
        }
    }
}
