using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class GameState
{
    public static bool Inited;
    public static BroadcastData BroadcastData;
    public static Option Option;
    public static GameData Data;
    public static int CurrentDay => Data.DayPassed + 1;
    public static void PassDayAndApplyEffects() 
    {
        var broadcastData = Data.BroadcastData != null ? Data.BroadcastData : BroadcastData;
        if (broadcastData == null) return;

        Data.DayPassed++;
        if (Data.IsCurrentDayChosenNodeTrue)
            ApplyEffect(broadcastData.TrueOption.Effects);
        else
            ApplyEffect(broadcastData.FalseOption.Effects);


    }
    public static void Start()
    {
        if (Inited) return;
        Data = new GameData();
        BroadcastData = null;
        Option = null;
        Inited = true;
    }
    public static void ApplyEffect(List<Effect> effects)
    {
        if (effects == null) return;

        foreach (var effect in effects)
        {
            if (effect == null) continue;

            int delta = effect.less ? -effect.Value : effect.Value;

            switch (effect.Type)
            {
                case Type.SAN:
                    Data.San = Mathf.Max(0, Data.San + delta);   // 不低于0
                    Debug.Log("San变化："+delta+"当前："+Data.San);
                    break;
                case Type.TrustofPeople:
                    Data.TrustOfPeople = Mathf.Max(0, Data.TrustOfPeople + delta);
                    Debug.Log("TrustofPeople变化：" + delta + "当前：" + Data.TrustOfPeople);
                    break;
                case Type.TrustofGove:
                    Data.TrustOfGove = Mathf.Max(0, Data.TrustOfGove + delta);
                    Debug.Log("TrustofGove变化：" + delta + "当前：" + Data.TrustOfGove);
                    break;
                default:
                    Debug.LogWarning($"[GameState] Unknown effect type: {effect.Type}");
                    break;
            }
        }
    }
}
public class GameData
{
    public List<bool> ChosenOpt = new List<bool>();
    public bool Ended;
    public int DayPassed;
    public int San = 50;
    public  int TrustOfPeople = 50;
    public  int TrustOfGove = 50;
    public  BroadcastData BroadcastData;
    public bool IsCurrentDayChosenNodeTrue => ChosenOpt[ChosenOpt.Count - 1];
}