using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public List<NPCInfo> NPCInfos = new List<NPCInfo>();

    public void FindDialogue(NPCName name)
    {

    }

}

public enum NPCName
{
    Player,
    Neighbour,
    Drunk,
    Cashier,
    Guard,
    Mayor,
    Police
}

[System.Serializable] public class NPCInfo
{
    public string npcName;
    public Transform talkingTransform;
    public List<DialogueFlag> flags = new List<DialogueFlag>();
}

[System.Serializable] public class DialogueFlag
{
    public string flagTag;
    public bool flag;
}
