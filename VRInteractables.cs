using UnityEngine;
using UnityEngine.Events;

public class VRInteractable : MonoBehaviour
{
    public UnityEvent onSelect;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("PlayerHand"))
        {
            Highlight(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("PlayerHand"))
        {
            Highlight(false);
        }
    }

    public void Interact()
    {
        onSelect.Invoke();
    }

    private void Highlight(bool enable)
    {
        Renderer renderer = GetComponent<Renderer>();
        if(renderer != null)
        {
            renderer.material.color = enable ? Color.yellow : Color.white;
        }
    }
}