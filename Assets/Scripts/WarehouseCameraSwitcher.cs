using UnityEngine;
using UnityEngine.InputSystem;

public class WarehouseCameraSwitcher : MonoBehaviour
{
    [Header("Assign 3 Cameras Here")]
    public Camera followCamera;
    public Camera topViewCamera;
    public Camera closeViewCamera;

    [Header("Current Camera State (Read Only)")]
    public int currentIndex = 0;
    public string currentViewName = "Follow View";

    private Camera[] cams;

    void Awake()
    {
        cams = new Camera[] { followCamera, topViewCamera, closeViewCamera };
    }

    void Start()
    {
        ActivateCamera(0);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            if (cams == null || cams.Length == 0) return;

            currentIndex = (currentIndex + 1) % cams.Length;
            ActivateCamera(currentIndex);
        }
    }

    void ActivateCamera(int index)
    {
        for (int i = 0; i < cams.Length; i++)
        {
            if (cams[i] != null)
            {
                cams[i].gameObject.SetActive(i == index);
            }
        }

        currentIndex = index;
        if (index == 0) currentViewName = "Follow View";
        else if (index == 1) currentViewName = "Top Arena View";
        else currentViewName = "Close Pick/Drop View";

        Debug.Log("Active Camera: " + currentViewName);
    }
}