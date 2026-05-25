using UnityEngine;

public class NeutronStar : MonoBehaviour
{
    public Transform center;
    public float orbitSpeed = 10f;
    public float orbitRadius = 5f;

    [Tooltip("Starting angle in degrees")]
    public float startAngle = 0f;

    private float angle;

    void Start()
    {
        angle = startAngle;
    }

    void Update()
    {
        angle += orbitSpeed * Time.deltaTime;

        float x = Mathf.Cos(angle * Mathf.Deg2Rad) * orbitRadius;
        float z = Mathf.Sin(angle * Mathf.Deg2Rad) * orbitRadius;

        transform.position = center.position + new Vector3(x, 3.5f, z);
    }
}