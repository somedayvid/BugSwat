using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine.UI;

public class LetterManager : MonoBehaviour
{
    public Texture2D letterSpriteSheet;
    public Dictionary<char, Sprite[]> charSpriteDictionary;

    public List<Image> letterHolder;
    public Transform sentenceParent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        charSpriteDictionary = new Dictionary<char, Sprite[]>();
        
        //3 is the number of frames, 26 is the amount of letters in the alphabet
        float letterWidth = letterSpriteSheet.width/26;
        float letterHeight = letterSpriteSheet.height/3;

        string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        
        for(int i = 0; i < alphabet.Length; i++)
        {
            Sprite[] tempArray = new Sprite[3];
            for(int j = 0; j < 3; j++)
            {                
                tempArray[j] = Sprite.Create(letterSpriteSheet, new Rect(letterWidth * i, letterHeight * j, letterWidth, letterHeight), Vector2.zero);
            }

            charSpriteDictionary.Add(alphabet[i], tempArray);
        }

        for(int i = 0; i < sentenceParent.childCount - 1; i++)
        {
            letterHolder.Add(sentenceParent.transform.GetChild(i).gameObject.GetComponent<Image>());
        }


    }

    private Vector2 sentenceAnchor = new Vector2(1.5f, 3.0f);

    public void UpdateLetters(string newSentence)
    {
        for(int i = 0; i < newSentence.Length; i++)
        {
            letterHolder[i].transform.position = new Vector2(sentenceAnchor.x + (i * 512), sentenceAnchor.y);
            if(newSentence[i] == ' ')
            {
                letterHolder[i].sprite = null;
            }
            else
            { 
                letterHolder[i].sprite = charSpriteDictionary[newSentence[i]][0]; 
                letterHolder[i].color = new Color32(255,255,255,255);
            }
            
        }
        StartCoroutine(NextFrame(newSentence));
    }

    private int counter = 0;

    private IEnumerator NextFrame(string newSentence)
    {
        newSentence = newSentence.ToUpper();
        counter++;
        if(counter >= 3){ counter = 0; }
        for(int i = 0; i < newSentence.Length; i++)
        {
            if(newSentence[i] != ' ')
            {
                letterHolder[i].sprite = charSpriteDictionary[newSentence[i]][counter];
            }
        }
        yield return new WaitForSeconds(0.25f);
        StartCoroutine(NextFrame(newSentence));
    }

    public void StopAnimation()
    {
        foreach(Image img in letterHolder)
        {
            img.sprite = null;
            img.color = new Color32(255,255,255,0);
        }
        StopAllCoroutines();
    }
}
