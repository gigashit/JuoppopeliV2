using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Dialogue", menuName = "Scriptable Objects/Dialogue")]
public class Line : ScriptableObject
{
    [TextArea(20, 20)]
    public string lineText;
    public AudioClip audioClip;
    public string flagTag;
    public bool exitAfter;
    public string flagToSet;
    public bool isDefault;
    public List<Response> responses = new List<Response>();
    public Line nextLine;
}
