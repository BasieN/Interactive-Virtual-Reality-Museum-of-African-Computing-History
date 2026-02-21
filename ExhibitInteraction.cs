using UnityEngine;

public class ExhibitInteraction : MonoBehaviour
{
    public GameObject infoPanel;
    public AudioSource narrationAudio;
    public CaesarCipherPuzzle puzzle; // Optional

    private bool isActive = false;

    public void ToggleExhibit()
    {
        isActive = !isActive;
        infoPanel.SetActive(isActive);

        if (isActive)
            narrationAudio?.Play();
        else
            narrationAudio?.Stop();
    }

    public void TrySolvePuzzle(string input)
    {
        if (puzzle != null)
            puzzle.CheckInput(input);
    }
}