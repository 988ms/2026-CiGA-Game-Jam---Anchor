using System.Collections.Generic;
using UnityEngine;

public static class GameAPI
{
    /// <summary>
    /// 获取游戏天数
    /// </summary>
    public static int GetCurrentDay => GameState.CurrentDay;


    /// <summary>
    /// 获取当前日期的新闻播报，若当日存在多个则随机返回一个
    /// </summary>
    /// <returns>匹配的 BroadcastData，若无匹配返回 null</returns>
    public static BroadcastData GetCurrentDayBroadcast()
    {
        var rst = BDDataBase.GetCurrentDayBroadcast();
        GameState.Data.BroadcastData = rst;
        GameState.BroadcastData = rst;
        return rst;
    }
    /// <summary>
    /// 获取当前日期的独白内容（每行一句）
    /// </summary>
    /// <returns>当日独白文本列表，若无匹配返回空列表</returns>
    public static List<string> GetCurrentDayMonologue()
    {
        return BDDataBase.GetCurrentDayMonologue();
    }    
    /// <summary>
    /// 获取前一天晚上的独白内容（每行一句）
    /// </summary>
    /// <returns>当日独白文本列表，若无匹配返回空列表</returns>
    public static List<string> GetCurrentNightMonologue()
    {
        return BDDataBase.GetCurrentNightMonologue();
    }
    /// <summary>
    /// 每日结束时，应用当前选项的效果并增加度过天数
    /// </summary>
    public static void DayPassApplayEffect()
    {
        GameState.PassDayAndApplyEffects();
    }
    /// <summary>
    /// 选择选项时，传入选项的真假，并返回该选项
    /// </summary>
    /// <param name="isChosenTrue"></param>
    /// <returns></returns>
    public static Option ChoseOption(bool isChosenTrue)
    {
        var broadcastData = GameState.Data.BroadcastData != null
            ? GameState.Data.BroadcastData
            : GameState.BroadcastData;

        if (broadcastData == null) return null;

        Option option;
        if (isChosenTrue)
        {
            option = broadcastData.TrueOption;
        }
        else
        {
            option = broadcastData.FalseOption;
        }

        GameState.Option = option;
        return option;
    }
    /// <summary>
    /// 每一天开始的时候加载一次
    /// </summary>
    public static void ApplyDayBeginEffect()
    {
        BDDataBase.CurrentDayEffect();
    }
    /// <summary>
    /// 获取San值
    /// </summary>
    public static int GetSan => GameState.Data.San;
    /// <summary>
    /// 获取民众信任
    /// </summary>
    public static int GetPeoPle =>GameState.Data.TrustOfPeople;
    /// <summary>
    /// 获取政府信任
    /// </summary>
    public static int GetGove => GameState.Data.TrustOfGove;
    /// <summary>
    /// 游戏开始时调用一次，清空进度记录
    /// </summary>
    public static void StartGame() { GameState.Start(); }
    /// <summary>
    /// 触发下一天的同一帧的时候触发这个代码，如果返回真，则调用GetEndingData，返回结局
    /// </summary>
    /// <returns></returns>
    public static bool TryGetEndingData()
    {
        return EndingDatabase.TryGetEnding();
    }
    /// <summary>
    /// 返回结局数据
    /// </summary>
    /// <returns></returns>
    public static EndingData GetEndingData()
    {
        return EndingDatabase.GetEndingData();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public static bool IsChosenStill()
    {
        if (GetCurrentDay == 1) return true;
        return GameState.Data.ChosenOpt[0] == GameState.Data.ChosenOpt[GameState.Data.ChosenOpt.Count - 1];
    }
}
