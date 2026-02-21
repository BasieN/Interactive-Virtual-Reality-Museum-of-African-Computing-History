using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VRPlayerSetup : MonoBehaviour
{
    public GameObject leftHand;
    public GameObject rightHand;

    void Start()
    {
        if(leftHand != null) leftHand.SetActive(true);
        if(rightHand != null) rightHand.SetActive(true);
    }
}