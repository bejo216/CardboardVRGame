using UnityEngine;

public class VRPickup : MonoBehaviour
{
    public Transform holdPoint; // Empty GameObject in front of camera
    private GameObject heldObject;
    void Update()
    {
        // Screen tap check (Cardboard uses mouse/touch)
        if (Input.GetMouseButtonDown(0))
        {
            if (heldObject == null)
            {
                TryPickup();
            }
            else
            {
                Drop();
            }
        }
    }

    void TryPickup()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 10f)) // 5f = pickup distance
        {
            ItemData item = hit.collider.GetComponent<ItemData>();
            if (item != null && item.isClickable)
            {
                heldObject = hit.collider.gameObject;
                heldObject.transform.SetParent(holdPoint);
                heldObject.transform.localPosition = Vector3.zero;
                heldObject.transform.localRotation = Quaternion.identity;

                Rigidbody rb = heldObject.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true; // stop physics while held
            }
        }
    }

    void Drop()
    {
        if (heldObject != null)
        {
            Rigidbody rb = heldObject.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = false;

            heldObject.transform.SetParent(null);
            heldObject = null;
        }
    }
}
