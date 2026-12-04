using UnityEngine;

public class WarehouseDropZone : MonoBehaviour
{
    [Header("Drop Zone Settings")]
    public string targetBoxTag = "Pickable";
    public Transform placeAnchor; // Agar chahein toh drop zone ke upar exact point set karein

    [Header("Visual Feedback (Optional)")]
    public Renderer zoneRenderer;
    public Material idleMaterial;
    public Material completedMaterial;

    [Header("Task Status (Read Only)")]
    public bool isTaskCompleted = false;
    public int completedTasksCount = 0;

    void Start()
    {
        if (zoneRenderer != null && idleMaterial != null)
        {
            zoneRenderer.material = idleMaterial;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetBoxTag))
        {
            // Check karein ke box abhi robot ke sath attach (carried) nahi hai
            if (other.transform.parent == null)
            {
                CompleteTask(other.gameObject);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        // Agar box drop zone ke andar drop hua hai aur abhi tak complete mark nahi hua
        if (!isTaskCompleted && other.CompareTag(targetBoxTag) && other.transform.parent == null)
        {
            CompleteTask(other.gameObject);
        }
    }

    void CompleteTask(GameObject boxObj)
    {
        isTaskCompleted = true;
        completedTasksCount++;

        if (placeAnchor != null)
        {
            boxObj.transform.position = placeAnchor.position;
            boxObj.transform.rotation = placeAnchor.rotation;
        }

        if (zoneRenderer != null && completedMaterial != null)
        {
            zoneRenderer.material = completedMaterial;
        }

        Debug.Log($"TASK COMPLETED! '{boxObj.name}' placed in Drop Zone. Total Completed: {completedTasksCount}");
    }
}