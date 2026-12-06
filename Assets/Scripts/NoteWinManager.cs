using UnityEngine;
using System.Collections.Generic;

public class NoteWinManager : MonoBehaviour
{
    [Range(3, 6)]
    public int requiredNotes = 3;

    public int collectedNotes = 0;

    private HashSet<string> collectedNoteIDs = new();

    public void CollectedNote(string noteID) 
    {
        if (collectedNoteIDs.Add(noteID)) 
        {
            collectedNotes++;

            Debug.Log("Notes Collected: " + collectedNotes + "/" + requiredNotes);

            if (HasEnoughNotes())
            {
                Debug.Log("Exit Unlocked");
            }
        }
       
    }

    public bool HasEnoughNotes()
    {
        return collectedNotes >= requiredNotes;
    }
}
