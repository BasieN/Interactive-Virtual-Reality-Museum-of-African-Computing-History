using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TeleportManager : MonoBehaviour
{
    public TeleportationArea teleportArea;

    void Start()
    {
        if (teleportArea != null)
            teleportArea.enabled = true;
    }
}