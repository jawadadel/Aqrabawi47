using UnityEngine;
using TMPro;

public class InteractionPromptUI : MonoBehaviour
{
    public static InteractionPromptUI Instance;
    public TMP_Text promptText;

    private void Awake()
    {
        Instance = this;
        Hide();
    }

    public void Show(string message)
    {
        if (promptText == null) return;
        promptText.gameObject.SetActive(true);
        promptText.text = message;
    }

    public void Hide()
    {
        if (promptText == null) return;
        promptText.text = "";
        promptText.gameObject.SetActive(false);
    }
}