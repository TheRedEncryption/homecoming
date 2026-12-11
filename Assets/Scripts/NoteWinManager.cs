using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class NoteWinManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text noteCounterText;
    [SerializeField] private TMP_Text objText;



    [Range(3, 6)]
    public int requiredNotes = 3;

    public int collectedNotes = 0;

    private HashSet<string> collectedNoteIDs = new();

    public void CollectedNote(string noteID) 
    {
        if (collectedNoteIDs.Add(noteID))
        {
            collectedNotes++;

            UpdateNoteCounter();
            UpdateObjective();

            Debug.Log("Notes Collected: " +
                collectedNotes + "/" + requiredNotes);

            if (HasEnoughNotes())
            {
                Debug.Log("Exit Unlocked");
            }
        }

    }

    private void Start()
    {
        UpdateNoteCounter();

        UpdateObjective();
    }

    private void UpdateObjective()
    {
        if (objText == null) return;

        if (HasEnoughNotes())
        {
            objText.text =
                "Find the exit and escape!";
        }
        else
        {
            objText.text =
                "Collect " + requiredNotes +
                " notes and avoid the creature.";
        }
    }

    private void UpdateNoteCounter() 
    {
        if (noteCounterText != null) 
        {
            noteCounterText.text =
                "Notes: " + collectedNotes + "/" + requiredNotes;
        }
    }


    public bool HasEnoughNotes()
    {
        return collectedNotes >= requiredNotes;
    }
}
