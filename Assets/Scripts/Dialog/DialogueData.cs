using UnityEngine;


[CreateAssetMenu(fileName ="NewDialogue",menuName ="Dialogue/DialogueData")]
public class DialogueData : ScriptableObject
{
    public DialogueNode[] nodes; //对话分支

    public string npcName;
    public DialogueData nextDialogue; 
}
[System.Serializable]
public class DialogueNode
{
    public string speaker;                 
    [TextArea(1, 3)]
    public string content;                    
    public float typingSpeed = 0.05f;         // 打字机效果速度
    public DialogueOption[] options;          
    public DialogueData nextDialogue;        
}

[System.Serializable]
public class DialogueOption
{
    public string optionText;              
    public int nextNodeIndex;                
}
