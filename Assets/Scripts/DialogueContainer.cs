using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "DialogueContainer", menuName = "Scriptable Objects/DialogueContainer")]
public class DialogueContainer : ScriptableObject
{
    public List<string> dialogue;

    public List<string> GetList()
    {
        return dialogue;
    }
}
