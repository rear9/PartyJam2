using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class dialogueController : MonoBehaviour
{
    public static dialogueController Instance { get; private set; }

    public Transform choicecontainer;

    public GameObject choicebuttonprefab;
    
    public GameObject DialoguePanel;


    public TMP_Text dialogueText;
    public GameObject interactIcon;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

    }

    public void ShowDialogueUI(bool show)
    {
        DialoguePanel.SetActive(show);
    }

    public void SetDialogueText(string text)
    {
        dialogueText.text = text;
    }

    public void setInteractIcon(bool show)
    {
        interactIcon.SetActive(show);
    }

    public void clearchoices()
    {
        foreach (Transform child in choicecontainer) Destroy(child.gameObject);
    }

    public GameObject CreateChoiceButton(string choiceText, UnityEngine.Events.UnityAction onClick)
    {
        
        GameObject choiceButton = Instantiate(choicebuttonprefab, choicecontainer);
        choiceButton.GetComponentInChildren<TMP_Text>().text = choiceText;
        choiceButton.GetComponent<Button>().onClick.AddListener(onClick);
        
        Debug.Log(choiceText);
        return choiceButton;
    }
}
