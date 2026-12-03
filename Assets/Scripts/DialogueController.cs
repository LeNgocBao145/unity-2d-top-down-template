using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueController : MonoBehaviour
{
    public static DialogueController Instance { get; private set; }

    public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText;
    public Image portraitImage;

    public Transform choicesContainer;
    public GameObject choiceButtonPrefab;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ShowDialogueUI(bool show)
    {
        dialoguePanel.SetActive(show);
    }

    public void SetNPCInfo(string npcName, Sprite npcPortrait)
    {
        nameText.SetText(npcName);
        portraitImage.sprite = npcPortrait;
    }

    public void SetDialogueText(string text)
    {
        dialogueText.SetText(text);
    }

    public void ClearChoices()
    {
        foreach (Transform child in choicesContainer)
        {
            Destroy(child.gameObject);
        }
    }

    public void CreateChoiceButtons(DialogueChoice choices, Action<int> onChoiceSelected)
    {
        ClearChoices();
        
        for (int j = 0; j < choices.choices.Length; j++)
        {
            GameObject buttonObj = Instantiate(choiceButtonPrefab, choicesContainer);
            TMP_Text buttonText = buttonObj.GetComponentInChildren<TMP_Text>();
            buttonText.SetText(choices.choices[j]);
            Button button = buttonObj.GetComponent<Button>();
            int nextDialogueIndex = choices.nextDialogueIndices[j];                
            button.onClick.AddListener(() => onChoiceSelected(nextDialogueIndex));
        }                    
    }
}
