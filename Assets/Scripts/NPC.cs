using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogueData;
    private DialogueController dialogueUI;

    private int dialogueIndex;
    private bool isDialogueActive, isTyping;

    private void Start()
    {
        dialogueUI = DialogueController.Instance;
    }

    public bool CanInteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
        if (dialogueData == null || (PauseController.isPaused && !isDialogueActive)) return;

        if(isDialogueActive)
        {
            //Next line
            NextLine();
        }
        else
        {
            //Start Dialogue
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        isDialogueActive = true;
        dialogueIndex = 0;
       
        dialogueUI.ShowDialogueUI(true);
        PauseController.SetPause(true);        
        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait);

        //Type Line
        DisplayCurrLines();
    }

    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();            
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
            return;
        }

        //Clear choices
        dialogueUI.ClearChoices();

        //Check end dialogue lines
        if(dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }

        //Check if there are choices for this line
        for(int i = 0; i < dialogueData.choices.Length; i++)
        {
            if (dialogueData.choices[i].dialogueIndex == dialogueIndex)
            {
                //Create choice buttons
                dialogueUI.CreateChoiceButtons(dialogueData.choices[i], ChooseOption);
                return;
            }
        }        

        if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            DisplayCurrLines();
        }
        else
        {
            EndDialogue();
        }        
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueUI.SetDialogueText("");
        foreach (char c in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text + c);
            SoundEffectManager.PlayVoice(dialogueData.npcVoice, dialogueData.voicePitch);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;

        if(dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    void ChooseOption(int nextIndex)
    {
        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrLines();
    }

    void DisplayCurrLines()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        PauseController.SetPause(false);
    }
}
