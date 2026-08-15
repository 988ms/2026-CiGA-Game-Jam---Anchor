using System.Collections.Generic;
using UnityEngine;
using System.Reflection;
using System;
//数据库的操作脚本
public static class SODatabase<T> where T : ScriptableObject, IHasID
{
    private static bool initialized = false;
    private static Dictionary<string, T> dict = new();
    private static List<T> list = new();

    // ========= 对外接口 =========

    public static T Get(string id)
    {
        EnsureInit();

        if (dict.TryGetValue(id, out var val))
            return val;

        Debug.LogError($"[SODatabase] Cannot find {typeof(T).Name} with ID: {id}");
        return null;
    }

    public static List<T> GetAll()
    {
        EnsureInit();
        return list;
    }

    public static bool TryGet(string id, out T value)
    {
        EnsureInit();
        return dict.TryGetValue(id, out value);
    }

    public static bool Contains(string id)
    {
        EnsureInit();
        return dict.ContainsKey(id);
    }

    // ========= 初始化 =========

    private static void EnsureInit()
    {
        if (!initialized)
            Init();
    }

    private static void Init()
    {
        initialized = true;

        string path = GetPath();

        T[] assets = Resources.LoadAll<T>(path);

        foreach (var asset in assets)
        {
            if (asset == null)
                continue;

            if (string.IsNullOrEmpty(asset.id))
            {
                Debug.LogError($"[SODatabase] Empty ID in {asset.name}");
                continue;
            }

            if (dict.ContainsKey(asset.id))
            {
                Debug.LogError($"[SODatabase] Duplicate ID: {asset.id}");
                continue;
            }

            dict.Add(asset.id, asset);
            list.Add(asset);
        }

        Debug.Log($"[SODatabase] {typeof(T).Name} loaded: {list.Count}");
    }

    private static string GetPath()
    {
        var attr = typeof(T).GetCustomAttribute<SOPathAttribute>();

        if (attr != null)
            return attr.Path;

        return "";
    }
}

[AttributeUsage(AttributeTargets.Class)]
public class SOPathAttribute : Attribute
{
    public string Path;

    public SOPathAttribute(string path)
    {
        Path = path;
    }
}