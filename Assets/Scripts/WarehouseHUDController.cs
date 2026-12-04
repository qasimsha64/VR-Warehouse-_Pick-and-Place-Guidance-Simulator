using UnityEngine;
using TMPro;

public class WarehouseHUDController : MonoBehaviour
{
    [Header("UI Reference")]
    public TextMeshProUGUI hudText;

    [Header("Simulation References")]
    public Transform robotTransform;
    public WarehousePickController pickController;
    public WarehouseDropZone dropZone;
    public WarehouseObstacleSensor obstacleSensor;
    public WarehouseCameraSwitcher cameraSwitcher;

    private float elapsedTime = 0f;

    void Update()
    {
        if (hudText == null) return;

        elapsedTime += Time.deltaTime;

        // Task stage determine karein
        string taskStage = "1. Go to Pick Zone";
        if (dropZone != null && dropZone.isTaskCompleted)
        {
            taskStage = "4. Task Completed";
        }
        else if (pickController != null && pickController.isCarrying)
        {
            taskStage = "3. Carry to Drop Zone";
        }
        else if (pickController != null && pickController.carriedObject != null)
        {
            taskStage = "2. Box Picked";
        }

        string safety = obstacleSensor != null ? obstacleSensor.safetyStatus : "N/A";
        string distText = obstacleSensor != null ? $"{obstacleSensor.nearestDistance:F2} m" : "N/A";
        string camName = cameraSwitcher != null ? cameraSwitcher.currentViewName : "Default";
        string posText = robotTransform != null
            ? $"({robotTransform.position.x:F1}, {robotTransform.position.z:F1})"
            : "(0.0, 0.0)";

        hudText.text = $"<b>HUD</b> | {taskStage}\n" +
                $"Safety: {safety} ({distText})\n" +
                $"Pos: {posText} | Cam: {camName} | {elapsedTime:F1}s";
    }
}
