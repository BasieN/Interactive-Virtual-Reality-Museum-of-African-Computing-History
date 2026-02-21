using UnityEngine;

public class ExhibitTrigger : MonoBehaviour
{
    public CaesarCipherPuzzle puzzle;
    public InfoPanel infoPanel;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("PlayerHand"))
        {
            puzzle?.CheckInput("");
            infoPanel?.ShowInfo("Exhibit Title", "This exhibit shows important history.");
        }
    }
}