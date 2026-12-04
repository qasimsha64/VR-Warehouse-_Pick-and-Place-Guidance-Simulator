using UnityEngine;
using UnityEngine.InputSystem;

public class WarehousePickController : MonoBehaviour
{
    [Header("Pick & Carry Settings")]
    public Transform carryMount;
    public float pickRange = 3.0f;
    public string pickableTag = "Pickable";

    [Header("Status (Read Only)")]
    public bool isCarrying = false;
    public GameObject carriedObject;

    private Collider carriedCollider;
    private Rigidbody carriedRb;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!isCarrying)
            {
                TryPickObject();
            }
            else
            {
                DropObject();
            }
        }
    }

    void TryPickObject()
    {
        GameObject[] pickables = GameObject.FindGameObjectsWithTag(pickableTag);
        GameObject nearestBox = null;
        float minDist = pickRange;

        foreach (GameObject obj in pickables)
        {
            float dist = Vector3.Distance(transform.position, obj.transform.position);
            if (dist <= minDist)
            {
                minDist = dist;
                nearestBox = obj;
            }
        }

        if (nearestBox != null)
        {
            carriedObject = nearestBox;
            isCarrying = true;

            carriedRb = carriedObject.GetComponent<Rigidbody>();
            if (carriedRb != null)
            {
                carriedRb.linearVelocity = Vector3.zero;
                carriedRb.angularVelocity = Vector3.zero;
                carriedRb.isKinematic = true;
            }

            carriedCollider = carriedObject.GetComponent<Collider>();
            if (carriedCollider != null)
            {
                carriedCollider.enabled = false;
            }

            if (carryMount != null)
            {
                carriedObject.transform.SetParent(carryMount);
                carriedObject.transform.localPosition = Vector3.zero;
                carriedObject.transform.localRotation = Quaternion.identity;
            }
            else
            {
                carriedObject.transform.SetParent(transform);
            }

            Debug.Log("Object Picked: " + carriedObject.name);
        }
        else
        {
            Debug.Log("No pickable object in range!");
        }
    }

    public void DropObject()
    {
        if (carriedObject == null) return;

        carriedObject.transform.SetParent(null);

        if (carriedCollider != null)
        {
            carriedCollider.enabled = true;
        }

        if (carriedRb != null)
        {
            carriedRb.isKinematic = false;
        }

        Debug.Log("Object Released: " + carriedObject.name);
        carriedObject = null;
        carriedCollider = null;
        carriedRb = null;
        isCarrying = false;
    }
}