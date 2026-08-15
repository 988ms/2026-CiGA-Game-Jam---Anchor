using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using static UnityEngine.Analytics.IAnalytic;

public static class BDDataBase
{
    // 天数 -> 该天所有 DayMonoLogue 的缓存字典
    private static Dictionary<int, List<DayMonoLogue>> _dayMonologueCache;

    // 原有公共属性保持不变
    public static List<BroadcastData> GetAllData => SODatabase<BroadcastData>.GetAll();
    public static DayMonoLogue GetDayMonoLogue => SODatabase<DayMonoLogue>.GetAll().FirstOrDefault();
    public static List<DayMonoLogue> GetAllMonoLogue => SODatabase<DayMonoLogue>.GetAll();
    public static int CurrentDay => GameState.CurrentDay;

    // 静态构造：初次访问时构建缓存
    static BDDataBase()
    {
        BuildDayMonologueCache();
    }

    /// <summary>
    /// 构建以天数为键的 DayMonoLogue 缓存
    /// </summary>
    private static void BuildDayMonologueCache()
    {
        _dayMonologueCache = new Dictionary<int, List<DayMonoLogue>>();
        var all = GetAllMonoLogue;
        if (all == null) return;

        foreach (var dm in all)
        {
            if (dm == null || string.IsNullOrEmpty(dm.id)) continue;

            // 从 ID 中提取第一个连续数字作为天数
            var match = Regex.Match(dm.id, @"\d+");
            if (!match.Success) continue;

            int day = int.Parse(match.Value);
            if (!_dayMonologueCache.ContainsKey(day))
                _dayMonologueCache[day] = new List<DayMonoLogue>();

            _dayMonologueCache[day].Add(dm);
        }
    }
    public static DayMonoLogue Get(string id)
    {
        return SODatabase<DayMonoLogue>.Get(id);
    }
    public static List<string> GetCurrentNightMonologue()
    {
        // 确保缓存有效
        if (_dayMonologueCache == null)
            BuildDayMonologueCache();

        int day = CurrentDay;
        if (!_dayMonologueCache.TryGetValue(day, out var dayList) || dayList.Count == 0)
            return new List<string>();
        var allNodes = new List<string>();

        //先加载这一天结束的独白
        string choice = GameState.Data.ChosenOpt[GameState.Data.ChosenOpt.Count - 1].ToString();
        var dayover = Get("Day" + (GameState.Data.DayPassed).ToString() + "End"+choice);
        Debug.Log(GameState.Data.DayPassed);
        if (dayover != null)
        {
            foreach (var mono in dayover.monoLogues)
            {
                if (mono.Nodes != null)
                    allNodes.AddRange(mono.Nodes);
            }
        }
        //在加载选项的独白
        string id = GameState.Data.BroadcastData.ID;
        var dayEvt = Get(id+choice);
        if(dayEvt != null)
        {
            foreach (var mono in dayEvt.monoLogues)
            {
                if (mono.Nodes != null)
                    allNodes.AddRange(mono.Nodes);
            }
        }

        //foreach (var dm in dayList)
        //{
        //    if (dm.monoLogues == null) continue;




        //    foreach (var mono in dm.monoLogues)
        //    {
        //        if (mono.Nodes != null)
        //            allNodes.AddRange(mono.Nodes);
        //    }
        //}
        return allNodes;
    }
    /// <summary>
    /// 获取当前日期的独白内容（每行一句）
    /// - 如果是当天开头(DayTime==true)：返回 "Day{CurrentDay}Start" 文件的所有节点，并置 DayTime=false
    /// - 如果不是开头：返回当天所有 DayMonoLogue 的全部节点（供后续自行筛选）
    /// </summary>
    /// <returns>当日独白文本列表，若无匹配返回空列表</returns>
    public static List<string> GetCurrentDayMonologue()
    {
        // 确保缓存有效
        if (_dayMonologueCache == null)
            BuildDayMonologueCache();

        int day = CurrentDay;
        if (!_dayMonologueCache.TryGetValue(day, out var dayList) || dayList.Count == 0)
            return new List<string>();

            string startId = $"Day{day}Start";
            var startMono = dayList.FirstOrDefault(dm =>
                dm.id.Equals(startId, System.StringComparison.OrdinalIgnoreCase));

            if (startMono != null && startMono.monoLogues != null)
            {
                return startMono.monoLogues
                    .Where(m => m.Nodes != null)
                    .SelectMany(m => m.Nodes)
                    .ToList();
            }

            return new List<string>(); // 没找到对应 Start 文件
 

        }
    

    // 如果你需要直接拿到当天的 DayMonoLogue 列表进行自定义匹配，可额外添加：
    public static List<DayMonoLogue> GetCurrentDayMonoLogues()
    {
        if (_dayMonologueCache == null)
            BuildDayMonologueCache();

        int day = CurrentDay;
        if (_dayMonologueCache.TryGetValue(day, out var list))
        {
                // 开头时返回仅包含 Start 文件的列表
                string startId = $"Day{day}Start";
                var start = list.FirstOrDefault(dm =>
                    dm.id.Equals(startId, System.StringComparison.OrdinalIgnoreCase));
                return start != null ? new List<DayMonoLogue> { start } : new List<DayMonoLogue>();
            
        }
        return new List<DayMonoLogue>();
    }

    public static void CurrentDayEffect()
    {
        DayMonoLogue dayMono = GetDayMonoLogue;
        if (dayMono == null || dayMono.monoLogues == null)
            return;

        MonoLogue matched = dayMono.monoLogues.FirstOrDefault(m => m.DayRequirement == CurrentDay);
        if (matched != null) 
        GameState.ApplyEffect(matched.Effects);
    }
    /// <summary>
    /// 获取当前日期的新闻播报，若当日存在多个则随机返回一个
    /// </summary>
    /// <returns>匹配的 BroadcastData，若无匹配返回 null</returns>
    public static BroadcastData GetCurrentDayBroadcast()
    {
        List<BroadcastData> allData = GetAllData;
        if (allData == null)
            return null;

        List<BroadcastData> matched = allData.Where(b => b.DayRequirement == CurrentDay).ToList();
        if (matched.Count == 0)
            return null;

        // 多个时随机选取（后续也可改为权重随机）
        int index = Random.Range(0, matched.Count);
        return matched[index];
    }
}