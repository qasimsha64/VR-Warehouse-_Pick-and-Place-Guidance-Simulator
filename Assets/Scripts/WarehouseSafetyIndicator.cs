using UnityEngine;

public class WarehouseSafetyIndicator : MonoBehaviour
{
    public WarehouseObstacleSensor sensor;
    public Renderer indicatorRenderer;
    public Color clearColor = Color.green;
    public Color cautionColor = Color.yellow;
    public Color dangerColor = Color.red;

    void Update()
    {
        if (sensor == null || indicatorRenderer == null) return;

        if (sensor.isObstacleNear)
        {
            indicatorRenderer.material.color = dangerColor;
        }
        else if (sensor.safetyStatus == "CAUTION / OBSTACLE AHEAD")
        {
            indicatorRenderer.material.color = cautionColor;
        }
        else
        {
            indicatorRenderer.material.color = clearColor;
        }
    }
}
