using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "EndingData", menuName = "Data/EndingData")]
public class EndingData : ScriptableObject,IHasID
{
    [Tooltip("这是ID")]
    public string ID;
    public string id => ID;

    [Tooltip("结局演出是否只有黑屏，否则还是新闻播报的逻辑")]
    public bool BlackScreenOnly;
    [Tooltip("正文")]
    public List<ContentNode> Content;
}

public static class EndingDatabase 
{
    public static GameData Data => GameState.Data;
    public static bool TryGetEnding() 
    {
        if (GameState.CurrentDay >= 7)
            return true;
        if (Data.San<=0)
            return true ;
        return false;
    }
    public static EndingData GetEndingData()
    {
        if (Data.San <= 0)
            return SODatabase<EndingData>.Get("EndingA");
        if (Data.TrustOfPeople >= 80)
            return SODatabase<EndingData>.Get("EndingD");
        if (Data.TrustOfPeople >= 50)
            return SODatabase<EndingData>.Get("EndingC");
        if (Data.TrustOfGove >= 50)
            return SODatabase<EndingData>.Get("EndingB");
        return null;
    }
}