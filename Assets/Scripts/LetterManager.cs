using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class LetterManager : MonoBehaviour
{
    public Texture2D letterSpriteSheet;
    public Dictionary<char, Sprite[]> charSpriteDictionary;

    public List<SpriteRenderer> sentenceHolders;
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
        UpdateLetters();
    }

    public string sentence = "WHATT";

    private void UpdateLetters()
    {
        for(int i = 0; i < sentence.Length; i++)
        {
            sentenceHolders[i].sprite = charSpriteDictionary[sentence[i]][0];
        }
        StartCoroutine("NextFrame");
    }

    private int counter = 0;

    private IEnumerator NextFrame()
    {
        counter++;
        if(counter >= 3){ counter = 0; }
        for(int i = 0; i < sentence.Length; i++)
        {
            sentenceHolders[i].sprite = charSpriteDictionary[sentence[i]][counter];
        }
        yield return new WaitForSeconds(0.25f);
        StartCoroutine("NextFrame");
    }
}
