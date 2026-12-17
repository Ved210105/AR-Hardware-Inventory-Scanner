using System.Collections;
using TMPro;
using UnityEngine;

public class ShowTextAfterDelay : MonoBehaviour
{
    // Reference to the TextMeshPro object
    public TextMeshProUGUI textMeshPro;

    // Text to display
    public string textToShow ;

    // Time delay in seconds
    public float delayInSeconds = 2f;

    void Start()
    {
        if (textMeshPro != null)
        {
            // Initially hide the text
            textMeshPro.text = "";

            // Start the coroutine to show text after delay
            StartCoroutine(ShowTextAfterDelayCoroutine());
        }
        else
        {
            Debug.LogError("Loaction Not Found.");
        }
    }

    private IEnumerator ShowTextAfterDelayCoroutine()
    {
        // Wait for the specified delay
        yield return new WaitForSeconds(delayInSeconds);

        // Set the text on the TextMeshPro object
        textMeshPro.text = textToShow;
    }
}
