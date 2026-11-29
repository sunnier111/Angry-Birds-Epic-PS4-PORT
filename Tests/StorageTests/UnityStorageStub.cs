namespace UnityEngine;

// Only the Unity boundary is simulated; the linked storage implementation is the actual game source.
public static partial class Application
{
    public static string persistentDataPath { get; set; }
}

public static class PlayerPrefs
{
    private static readonly Dictionary<string, object> values = new();
    public static int GetInt(string key, int fallback = 0) => values.TryGetValue(key, out var v) ? (int)v : fallback;
    public static float GetFloat(string key, float fallback = 0) => values.TryGetValue(key, out var v) ? (float)v : fallback;
    public static string GetString(string key, string fallback = "") => values.TryGetValue(key, out var v) ? (string)v : fallback;
    public static void SetString(string key, string value) => values[key] = value;
    public static bool HasKey(string key) => values.ContainsKey(key);
    public static void DeleteKey(string key) => values.Remove(key);
    public static void DeleteAll() => values.Clear();
    public static void Save() { }
}
