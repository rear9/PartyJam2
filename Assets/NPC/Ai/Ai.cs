using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Ai : MonoBehaviour, IInteracble
{
    private dialogueController dialogueUI;

    public AIDialogue DialogueData;

    private int dialogueIndex;
    private bool isTyping, isDialogueActive;

    private void Start()
    {
        dialogueUI = dialogueController.Instance;
    }

    public bool Caninteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
        if(isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        isDialogueActive = true;
        dialogueIndex = 0;
        dialogueUI.setInteractIcon(false);
        dialogueUI.ShowDialogueUI(true);

        displaycurrentline();

    }

        void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueUI.SetDialogueText(DialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
            return;
        }

        //clear choices
        dialogueUI.clearchoices();

        //check if choices && display them

        foreach(DialogueChoice dialogueChoice in DialogueData.choices)
        {
            if(dialogueChoice.dialogueIndex == dialogueIndex)
            {
                //display choices
                displaychoices(dialogueChoice);
                return;
            }
        }
        if (++dialogueIndex <  DialogueData.dialogueLines.Length)
        {
            displaycurrentline();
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

        foreach (char letter in DialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter);
            Debug.Log(letter);
            yield return new WaitForSeconds(DialogueData.TypingSpeed);
        }

        isTyping = false;

    }

    void displaychoices(DialogueChoice choice)
    {
        for (int i = 0; i < choice.choices.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndexes[i];
            dialogueUI.CreateChoiceButton(choice.choices[i], () => chooseOption(nextIndex));
        }
    }

    void chooseOption(int nextIndex)
    {
        dialogueIndex = nextIndex;
        dialogueUI.clearchoices();
        displaycurrentline();
    }

    void displaycurrentline()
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
    }
}
