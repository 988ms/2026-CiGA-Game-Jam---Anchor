using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "BroadcastData", menuName = "Data/BroadcastData")]
public class BroadcastData : ScriptableObject, IHasID
{
    public string id => ID;
    [Tooltip("英文ID，不要重复")]
    public string ID;
    [Tooltip("新闻的标题，这是玩家每一天触发选项之前看到的第一篇摘要")]
    public string Title;
    [Tooltip("这是第几天触发的事件")]
    public int DayRequirement;
    [Tooltip("触发权重")]
    public int Weight;
    [Tooltip("正文内容，点开报告标题可以查看")]
    [TextArea(4, 50)]
    public List<string> Descriptions;
    [Tooltip("真选项")]
    public Option TrueOption;
    [Tooltip("隐瞒选项")]
    public Option FalseOption;
}
[System.Serializable]
public class Option
{
    [Tooltip("该播报选项的正文摘要")]
    public string Name;

    [Tooltip("正文")]
    public List<ContentNode> Content;
    [Tooltip("该选择的效果")]
    public List<Effect> Effects;
}
[System.Serializable]
public class ContentNode
{
    [Tooltip("每一行正文的内容")]
    public string Content;
}
[System.Serializable]
public class Effect
{
    [Tooltip("影响的数值类型")]
    public Type Type;
    [Tooltip("如果是减少则勾选，否则默认增加数值")]
    public bool less;
    [Tooltip("数值")]
    public int Value;
}
public enum Type
{
    SAN,
    TrustofPeople,
    TrustofGove
}