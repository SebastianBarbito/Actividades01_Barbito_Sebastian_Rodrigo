using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Duración del día en segundos reales")]
    public float dayDurationInSeconds = 120f;

    private void Update()
    {
        // Ángulo de rotación por segundo (360 grados en un día completo)
        float rotationPerSecond = 360f / dayDurationInSeconds;

        // Rotar suavemente la luz direccional en el eje X
       transform.Rotate(Vector3.right, rotationPerSecond * Time.deltaTime, Space.World);
    }
}
