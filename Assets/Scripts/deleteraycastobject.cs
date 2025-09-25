using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastClickDestroy : MonoBehaviour
{
    public float maxDistance = 10f; // how far the ray reaches

    void Update()
    {
        // Detect screen tap (Cardboard VR / mobile)
        Touchscreen ts = Touchscreen.current;
        if (ts != null && ts.primaryTouch.press.isPressed)
        {
            var phase = ts.primaryTouch.phase.ReadValue();
            if (phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                ShootRay();
            }
        }

        // Optional: detect left mouse click in editor
        if (Input.GetMouseButtonDown(0))
        {
            ShootRay();
        }
    }

    void ShootRay()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;

        // Raycast without layer mask
        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            Debug.Log("Hit: " + hit.collider.name + " — deleting it!");
            Destroy(hit.collider.gameObject);
        }
        else
        {
            Debug.Log("Raycast hit nothing.");
        }
    }
}
