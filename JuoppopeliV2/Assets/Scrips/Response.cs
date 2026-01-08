using UnityEngine;

[CreateAssetMenu(fileName = "Response", menuName = "Scriptable Objects/Response")]
public class Response : ScriptableObject
{
    [TextArea(20, 20)]
    public string responseText;
    public AudioClip audioClip;
    public Line nextLine;
    public SpecialResponseAction specialAction;
    public bool exitAfter;
    public string flagToSet;
}

public enum SpecialResponseAction
{
    None,
    Gamble,
    RobGamblingMachine,
    BuyLiquor
}
