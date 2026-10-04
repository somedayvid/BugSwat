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
    public Transform anchorObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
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
                tempArray[j] = Sprite.Create(
                    letterSpriteSheet, 
                    new Rect(
                        letterWidth * i, 
                        letterHeight * j, 
                        letterWidth, 
                        letterHeight), 
                    Vector2.zero);
            }

            charSpriteDictionary.Add(alphabet[i], tempArray);
        }

        for(int i = 0; i < sentenceParent.childCount - 1; i++)
        {
            letterHolder.Add(sentenceParent.transform.GetChild(i).gameObject.GetComponent<Image>());
        }
    }

    public void UpdateLetters(string newSentence)
    {
        RectTransform rt = anchorObj.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector3(
            UnityEngine.Random.Range(rt.anchoredPosition.x + 50, rt.anchoredPosition.x + 60), 
            UnityEngine.Random.Range(rt.anchoredPosition.y - 400, rt.anchoredPosition.y + 400));
        for(int i = 0; i < newSentence.Length; i++)
        {
            letterHolder[i].rectTransform.anchoredPosition = new Vector2(
                i * UnityEngine.Random.Range(95,98), 
                0f);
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

        newSentence = newSentence.ToUpper();

        for(int i = 0; i < newSentence.Length; i++)
        {
            if(newSentence[i] != ' ')
            {
                StartCoroutine(LetterFrame(i, newSentence[i], -1));
            }
        }
    }

    private IEnumerator LetterFrame(int index, char letter, int frame)
    {
        frame++;
        if(frame >= 3){ frame = 0; }
        letterHolder[index].sprite = charSpriteDictionary[letter][frame];
        yield return new WaitForSeconds(Random.Range(0.20f, 0.31f));
        StartCoroutine(LetterFrame(index, letter, frame));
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
