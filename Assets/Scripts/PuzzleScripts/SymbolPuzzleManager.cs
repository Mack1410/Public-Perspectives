using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SymbolPuzzleManager : NetworkBehaviour
{
    public List<int> puzzleCombination = new List<int>();

    public int[] completionCombination = new int[4];

    public SymbolClickAction button1;
    public SymbolClickAction button2;
    public SymbolClickAction button3;
    public SymbolClickAction button4;

    public GameObject leftSymbolDoor;
    public GameObject rightSymbolDoor;

    public Vector3 leftEnd;
    public Vector3 rightEnd;

    public AudioSource failSound;
    public AudioSource successSound;

    public void AddToCombination(int combinationNumber)
    {
        puzzleCombination.Add(combinationNumber);

        if (puzzleCombination.Count >= 4)
        {
            if (TryCombination())
            {
                CompletePuzzle();
                successSound.Play();
            }
            else
            {
                failSound.Play();
                puzzleCombination.Clear();
                button1.ResetButton();
                button2.ResetButton();
                button3.ResetButton();
                button4.ResetButton();
            }
        }
    }

    private bool TryCombination()
    {
        return puzzleCombination.SequenceEqual(completionCombination);
    }

    private void CompletePuzzle()
    {
        Debug.Log("Symbol Puzzle Combination entered correctly");
        StartCoroutine(OpenDoors(10));
    }
    public IEnumerator OpenDoors(float seconds)
    {
        float elapsedTime = 0;
        Quaternion startingRotLeft = leftSymbolDoor.transform.rotation;
        Quaternion startingRotRight = rightSymbolDoor.transform.rotation;

        while (elapsedTime < seconds)
        {
            leftSymbolDoor.transform.rotation = Quaternion.Slerp(startingRotLeft, Quaternion.Euler(leftEnd), (elapsedTime / seconds));
            rightSymbolDoor.transform.rotation = Quaternion.Slerp(startingRotRight, Quaternion.Euler(rightEnd), (elapsedTime / seconds));

            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        leftSymbolDoor.transform.rotation = Quaternion.Euler(leftEnd);
        rightSymbolDoor.transform.rotation = Quaternion.Euler(rightEnd);

    }
}
