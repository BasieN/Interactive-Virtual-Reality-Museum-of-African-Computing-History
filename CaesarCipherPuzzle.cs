using UnityEngine;
using UnityEngine.UI;

public class CaesarCipherPuzzle : MonoBehaviour
{
    public InputField userInputField;
    public Text outputText;
    public string correctAnswer = "FREEDOM";
    public int shift = 3;

    public PuzzleProgression progressionManager;
    public int puzzleIndex = 0;

    public void CheckInput(string input)
    {
        string userInput = string.IsNullOrEmpty(input) ? userInputField.text.ToUpper() : input.ToUpper();

        if (userInput == correctAnswer)
        {
            outputText.text = "Correct! Exhibit unlocked.";
            progressionManager?.CompletePuzzle(puzzleIndex);
        }
        else
        {
            outputText.text = "Incorrect. Try again!";
        }
    }

    public string EncodeMessage(string message)
    {
        char[] buffer = message.ToUpper().ToCharArray();
        for (int i = 0; i < buffer.Length; i++)
        {
            if (char.IsLetter(buffer[i]))
            {
                char letter = buffer[i];
                letter = (char)(((letter - 'A' + shift) % 26) + 'A');
                buffer[i] = letter;
            }
        }
        return new string(buffer);
    }
}