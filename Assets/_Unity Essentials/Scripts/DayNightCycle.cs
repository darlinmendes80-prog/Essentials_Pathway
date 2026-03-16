using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("How many real seconds a full in-game day takes")]
    public float dayDurationInSeconds = 120f;

    void Update()
    {
        float rotationPerSecond = 360f / dayDurationInSeconds;
        transform.Rotate(Vector3.right * rotationPerSecond * Time.deltaTime);
    }
}