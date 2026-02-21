using UnityEngine;
using TMPro;

public class InfoPanel : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public GameObject panel;

    public void ShowInfo(string title, string description)
    {
        titleText.text = title;
        descriptionText.text = description;
        panel.SetActive(true);
    }

    public void HideInfo()
    {
        panel.SetActive(false);
    }
}