using System;
using System.IO;
using System.Text;
using UnityEngine;

public class WarehouseTelemetryLogger : MonoBehaviour
{
    [Header("Log File Settings")]
    public string fileName = "WarehouseLog.csv";
    public float logInterval = 0.2f; // Kitne seconds baad aik row save ho

    [Header("Simulation References")]
    public Transform robotTransform;
    public WarehousePickController pickController;
    public WarehouseDropZone dropZone;
    public WarehouseObstacleSensor obstacleSensor;
    public WarehouseCameraSwitcher cameraSwitcher;

    private string filePath;
    private float timer = 0f;
    private float elapsedRunTime = 0f;

    void Start()
    {
        // Project root ya persistentDataPath mein CSV file create karein
        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        filePath = Path.Combine(projectRoot, fileName);

        string header = "timestamp_s,pos_x,pos_z,task_stage,is_carrying,task_completed,nearest_obstacle_m,safety_status,camera_view";
        File.WriteAllText(filePath, header + Environment.NewLine, Encoding.UTF8);

        Debug.Log("Logging to CSV: " + filePath);
    }

    void Update()
    {
        elapsedRunTime += Time.deltaTime;
        timer += Time.deltaTime;

        if (timer >= logInterval)
        {
            timer = 0f;
            WriteRow();
        }
    }

    void WriteRow()
    {
        if (robotTransform == null) return;

        string taskStage = "Go to Pick Zone";
        if (dropZone != null && dropZone.isTaskCompleted)
        {
            taskStage = "Task Completed";
        }
        else if (pickController != null && pickController.isCarrying)
        {
            taskStage = "Carry to Drop Zone";
        }
        else if (pickController != null && pickController.carriedObject != null)
        {
            taskStage = "Box Picked";
        }

        bool carrying = pickController != null && pickController.isCarrying;
        bool completed = dropZone != null && dropZone.isTaskCompleted;
        float dist = obstacleSensor != null ? obstacleSensor.nearestDistance : -1f;
        string safety = obstacleSensor != null ? obstacleSensor.safetyStatus : "N/A";
        string cam = cameraSwitcher != null ? cameraSwitcher.currentViewName : "Default";

        string line = $"{elapsedRunTime:F2},{robotTransform.position.x:F2},{robotTransform.position.z:F2},\"{taskStage}\",{carrying},{completed},{dist:F2},\"{safety}\",\"{cam}\"";

        File.AppendAllText(filePath, line + Environment.NewLine, Encoding.UTF8);
    }
}
