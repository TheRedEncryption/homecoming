using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class PhysicalTrigger : MonoBehaviour
{
    [SerializeField] private string requiredTag = "Player";
    [SerializeField] private bool triggerOnce = false;
    public UnityEvent onTrigger;
    private bool hasTriggered = false;

    [Header("Win Requirements")]
    [SerializeField] private bool requiresNotes = false;
    [SerializeField] private NoteWinManager noteWinManager;

    private void OnTriggerEnter(Collider other)
    {
        if (triggerOnce && hasTriggered) return;

        if (other.CompareTag(requiredTag))
        {
            if (requiresNotes)
            {
                if (noteWinManager == null)
                {
                    Debug.LogWarning("Note Win Manager is missing!");
                        return;
                }

                if (!noteWinManager.HasEnoughNotes())
                {
                    Debug.Log("You Need more notes!");
                        return;
                }
            }

            hasTriggered = true;
            onTrigger?.Invoke();

            if (triggerOnce)
            {
                GetComponent<Collider>().enabled = false;
            }
        }
    }
}