using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class InfoPanelUI : MonoBehaviour
{
    public ExhibitInteraction exhibit;

    public void OnActivate(XRBaseInteractor interactor)
    {
        exhibit.ToggleExhibit();
    }
}