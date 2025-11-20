using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public Text dialogueText;
    public Dialogue dialogue;
    public GameObject dialogueUI;
    private Queue<string> sentences;
    public GameObject pauseButton;


    private static HashSet<string> shownDialogues = new HashSet<string>();
    void Start()
    {

        string sceneName = SceneManager.GetActiveScene().name;

        if (shownDialogues.Contains(sceneName))
        {
            dialogueUI.SetActive(false);
            pauseButton.SetActive(true);
            
            return;
        }

        
        sentences = new Queue<string>();
        pauseButton.SetActive(false);
        if (Player.inputEnabled) Player.inputEnabled = false;

        foreach (string sentence in dialogue.sentence)
        {
            sentences.Enqueue(sentence);
        }

        LoadNextSentence();

        
        shownDialogues.Add(sceneName);

        
    }

   
    
    public void LoadNextSentence()
    {
        if (sentences.Count == 0) {

            if (dialogueUI != null)
            {
                
                RectTransform uiRect = dialogueUI.GetComponent<RectTransform>();

                
                Vector3 targetPos = uiRect.anchoredPosition - new Vector2(0, 900);

                
                LeanTween.move(uiRect, targetPos, 0.5f).setEaseInOutQuad().setOnComplete(() =>
                {
                    dialogueUI.SetActive(false);
                    pauseButton.SetActive(true);
                    Player.inputEnabled = true;

                    
                    uiRect.anchoredPosition += new Vector2(0, 900);
                });
            }

            return;


  

        }
        StopAllCoroutines();

        StartCoroutine(TypingWords());
        
        
    }


    IEnumerator TypingWords()
    {
        
        string line = sentences.Dequeue();
        dialogueText.text = "";

        foreach (char letter in line.ToCharArray())
        {
            dialogueText.text += letter;
            yield return null;
        }
    }

        public static void ResetAllDialogues()
        {
        shownDialogues.Clear();
        }
}

