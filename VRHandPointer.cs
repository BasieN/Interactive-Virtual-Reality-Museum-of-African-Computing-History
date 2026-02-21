using UnityEngine;

public class VRHandPointer : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public float maxDistance = 5f;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if(Physics.Raycast(ray, out hit, maxDistance))
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, hit.point);

            if(Input.GetButtonDown("Fire1"))
            {
                hit.collider.GetComponent<VRInteractable>()?.Interact();
            }
        }
        else
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, transform.position + transform.forward * maxDistance);
        }
    }
}