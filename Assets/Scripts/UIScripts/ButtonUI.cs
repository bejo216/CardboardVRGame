using UnityEngine;

public class VRButton : MonoBehaviour
{
    public Color normalColor = Color.white;
    public Color hoverColor = Color.green;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material.color = normalColor;
    }

    void Update()
    {
        // Cast a ray from the camera forward
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider == GetComponent<Collider>())
            {
                rend.material.color = hoverColor;

                // Check for Cardboard button press
                if (Google.XR.Cardboard.Api.IsTriggerPressed)
                {
                    OnClick();
                }
            }
            else
            {
                rend.material.color = normalColor;
            }
        }
        else
        {
            rend.material.color = normalColor;
        }
    }

    void OnClick()
    {
        Debug.Log("Button Clicked!");
        // Put your button logic here
    }
}
