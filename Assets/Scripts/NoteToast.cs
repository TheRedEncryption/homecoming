using System.Collections;
using UnityEngine;
using TMPro;

public class NoteToast : MonoBehaviour
{
    private TMP_Text toastUI;
    [SerializeField] private GameObject background;
    [SerializeField] private float displayTime = 10.0f;
    private Coroutine activeToastRoutine;

    private void Awake()
    {
        if (toastUI == null)
        {
            toastUI = GetComponent<TMP_Text>();
        }
        toastUI.enabled = false;
        background.SetActive(false);
    }

    public void DisplayToast(string toastText)
    {
        if (activeToastRoutine != null)
        {
            StopCoroutine(activeToastRoutine);
        }

        activeToastRoutine = StartCoroutine(ShowToastRoutine(toastText));
    }

    private IEnumerator ShowToastRoutine(string toastText)
    {
        toastUI.text = toastText;
        toastUI.enabled = true;
        background.SetActive(true);

        yield return new WaitForSeconds(displayTime);

        toastUI.enabled = false;
        activeToastRoutine = null;
        background.SetActive(false);
    }
}
