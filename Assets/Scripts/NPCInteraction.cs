using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class NPCInteraction : MonoBehaviour
{
    [Header("NPC Data")]
    public string npcName = "Villager";

    [TextArea(3, 5)]
    public string dialogMessage = "Hello traveler! Lovely day in the isometric grid.";

    [Header("Battle Settings")]
    public bool startsBattle = false;

    [Tooltip("How long to show the dialogue before entering the battle.")]
    public float battleDelay = 1f;

    private bool playerIsNear = false;
    private bool interactionTriggered = false;

    void Update()
    {
        // Only check for input if the player is near the NPC
        if (!playerIsNear) return;

        bool interactPressed = false;

        // Keyboard
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("Interact triggered via Keyboard (E Key)!");
            interactPressed = true;
        }

        // Gamepad
        if (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)
        {
            Debug.Log("Interact triggered via Gamepad (A Button / South Button)!");
            interactPressed = true;
        }

        // Fire interaction
        if (interactPressed)
        {
            ToggleDialog();
        }
    }

    void ToggleDialog()
    {
        if (DialogManager.Instance == null)
        {
            Debug.LogError("No DialogManager instance found in the scene!");
            return;
        }

        // Prevent the player from triggering the interaction multiple times
        if (interactionTriggered)
            return;

        if (DialogManager.Instance.IsDialogActive())
        {
            DialogManager.Instance.CloseDialog();
        }
        else
        {
            // Show the dialogue normally
            DialogManager.Instance.ShowDialog(npcName, dialogMessage);

            // If this NPC starts a battle, begin the battle sequence
            if (startsBattle)
            {
                interactionTriggered = true;
                StartCoroutine(StartBattle());
            }
        }
    }

    IEnumerator StartBattle()
    {
        // Give the player time to see the dialogue
        yield return new WaitForSeconds(battleDelay);

        Debug.Log("Starting battle!");

        SceneManager.LoadScene("BattleScreen");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;

            if (DialogManager.Instance != null)
            {
                DialogManager.Instance.CloseDialog();
            }
        }
    }
}
