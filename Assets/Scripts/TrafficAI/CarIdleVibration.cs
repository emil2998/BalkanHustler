using UnityEngine;

public class CarIdleVibration : MonoBehaviour
{
    [SerializeField] float positionAmount = 0.015f;
    [SerializeField] float rotationAmount = 0.3f;
    [SerializeField] float speed = 8f;

    Vector3 startLocalPos;
    Quaternion startLocalRot;
    [SerializeField] CarAI car;
    void Awake()
    {
        startLocalPos = transform.localPosition;
        startLocalRot = transform.localRotation;
    }

    void LateUpdate()
    {
        float speed01 = Mathf.InverseLerp(0f, car.maxSpeed, car.CurrentSpeed);
        float noise = Mathf.PerlinNoise(Time.time * speed, 0f) - 0.5f;

        float pos = positionAmount * speed01;
        float rot = rotationAmount * speed01;

        transform.localPosition = startLocalPos +
            new Vector3(noise * pos, 0f, noise * pos);

        transform.localRotation = startLocalRot *
            Quaternion.Euler(0f, noise * rot, 0f);
    }
}
