using UnityEngine;
using UnityEngine.UI;

public class CipherHint : MonoBehaviour
{
    public Text hintText;
    private string[] hints = {
        "Remember the shift is 3.",
        "Try shifting letters backwards.",
        "Look at the first letter of the answer."
    };
    private int currentHint = 0;

    public void ShowNextHint()
    {
        if(currentHint < hints.Length)
        {
            hintText.text = hints[currentHint];
            currentHint++;
        }
        else
        {
            hintText.text = "No more hints available!";
        }
    }

    public void ResetHints()
    {
        currentHint = 0;
        hintText.text = "";
    }
}