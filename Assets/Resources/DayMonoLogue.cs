using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "DayMonoLogue", menuName = "Data/DayMonoLogue")]
public class DayMonoLogue : ScriptableObject,IHasID
{
    public string id => ID;
    public string ID;
    public List<MonoLogue> monoLogues;
}
[System.Serializable]
public class MonoLogue
{
    [Tooltip("这是第几天的内容")]
    public int DayRequirement;
    [Tooltip("每一行的独白内容")]
    public List<string> Nodes;
    [Tooltip("这一天的初始效果")]
    public List<Effect> Effects;

}
