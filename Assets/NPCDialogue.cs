using UnityEngine;

[CreateAssetMenu(fileName = "NewNPCDialogue", menuName = "NPC Dialogue")]
public class NPCDialogue : ScriptableObject
{
    public string npcName;
    public Sprite npcPortrait;
    public string[] dialogueLines;
    public float autoProgressDelay = 2.0f; // Delay before auto progressing to the next line
    public bool[] autoProgressLines; // Array to determine if each line should auto progress
    public bool[] endDialogueLines;
    public float typingSpeed = 0.1f;
    public AudioClip npcVoice;
    public float voicePitch = 1.0f;

    public DialogueChoice[] choices;
}

[System.Serializable]
public class DialogueChoice
{
    public int dialogueIndex; // Index of the dialogue line to jump to
    public string[] choices;
    public int[] nextDialogueIndices; // Indices of the next dialogue lines for each choice
}