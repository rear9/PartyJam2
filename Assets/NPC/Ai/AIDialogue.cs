using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "AIDialogue", menuName = "Scriptable Objects/AIDialogue")]
public class AIDialogue : ScriptableObject
{
    public string[] dialogueLines;
    public float TypingSpeed;
    internal static void SetText(string name)
    {
        throw new NotImplementedException();
    }

    public DialogueChoice[] choices;
}

[System.Serializable]

public class DialogueChoice
{
    public int dialogueIndex; //choices appear
    public string[] choices; //responses

    public int[] nextDialogueIndexes; //where the choice leads

}

