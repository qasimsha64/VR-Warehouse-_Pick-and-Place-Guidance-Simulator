using UnityEngine;

public class WarehouseObstacleSensor : MonoBehaviour
{
    [Header("Sensor Settings")]
    public Transform sensorOrigin;      // Robot ke front ka point (agar khali ho toh transform use hoga)
    public float scanDistance = 4.0f;   // Kitni doori tak obstacle check karna hai
    public float warningDistance = 1.5f;// Is distance se kam aate hi safety warning on hogi
    public LayerMask obstacleLayer;     // Shelves / walls ki layer (agar khali ho toh sab detect karega)

    [Header("Live Status (Read Only)")]
    public float nearestDistance = 999f;
    public bool isObstacleNear = false;
    public string safetyStatus = "CLEAR";

    void Update()
    {
        Vector3 origin = sensorOrigin != null ? sensorOrigin.position : transform.position + Vector3.up * 0.4f;
        Vector3 forward = transform.forward;

        RaycastHit hit;
        bool hasHit;

        if (obstacleLayer.value != 0)
        {
            hasHit = Physics.Raycast(origin, forward, out hit, scanDistance, obstacleLayer);
        }
        else
        {
            hasHit = Physics.Raycast(origin, forward, out hit, scanDistance);
        }

        if (hasHit)
        {
            nearestDistance = hit.distance;
            isObstacleNear = hit.distance <= warningDistance;
            safetyStatus = isObstacleNear ? "DANGER / TOO CLOSE" : "CAUTION / OBSTACLE AHEAD";
            Debug.DrawLine(origin, hit.point, isObstacleNear ? Color.red : Color.yellow);
        }
        else
        {
            nearestDistance = scanDistance;
            isObstacleNear = false;
            safetyStatus = "CLEAR";
            Debug.DrawRay(origin, forward * scanDistance, Color.green);
        }
    }
}
