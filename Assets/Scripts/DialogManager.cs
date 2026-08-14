using UnityEngine;
using TMPro;

public class DialogManager : MonoBehaviour
{
    public static DialogManager Instance { get; private set; }

    [Header("UI Elements")]
    public GameObject dialogBox;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogText;

    private bool isDialogActive = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this);
            return;
        }

        if (dialogBox != null) dialogBox.SetActive(false);
    }
    void Start()
    {
        // Force a complete wipe and hide at game startup
        if (dialogBox != null)
        {
            dialogBox.SetActive(false);
        }

        if (nameText != null) nameText.text = string.Empty;
        if (dialogText != null) dialogText.text = string.Empty;
    }


    public void ShowDialog(string npcName, string text)
    {
        isDialogActive = true;
        nameText.text = npcName;
        dialogText.text = text;
        dialogBox.SetActive(true);
    }

    public void CloseDialog()
    {
        isDialogActive = false;

        // 1. Hide the visual UI frame box
        if (dialogBox != null)
        {
            dialogBox.SetActive(false);
        }

        // 2. Explicitly wipe the text strings so nothing leaks or remains visible
        if (nameText != null) nameText.text = string.Empty;
        if (dialogText != null) dialogText.text = string.Empty;
    }

    public bool IsDialogActive()
    {
        return isDialogActive;
    }
}
