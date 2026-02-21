using UnityEngine;

public class PuzzleProgression : MonoBehaviour
{
    public GameObject[] exhibits;
    private bool[] puzzleCompleted;

    void Start()
    {
        puzzleCompleted = new bool[exhibits.Length];
        for(int i = 0; i < exhibits.Length; i++)
        {
            exhibits[i].SetActive(false);
            puzzleCompleted[i] = false;
        }
    }

    public void CompletePuzzle(int index)
    {
        if (index >= 0 && index < puzzleCompleted.Length && !puzzleCompleted[index])
        {
            puzzleCompleted[index] = true;
            exhibits[index].SetActive(true);
            Debug.Log("Exhibit " + index + " unlocked!");
        }
    }
}