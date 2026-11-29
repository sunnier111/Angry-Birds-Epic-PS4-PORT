using System.Globalization;
using System.Text;
using System.Text.Json;
using UnityEngine;

var root = Path.Combine(Path.GetTempPath(), "EpicPortStorageTests-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
Application.persistentDataPath = Path.Combine(root, "lab");
var culture = CultureInfo.CurrentCulture;
var checks = new List<object>();
int failed = 0;
void Check(string name, Action run)
{
    string error = null;
    try { run(); } catch (Exception ex) { failed++; error = ex.ToString(); }
    checks.Add(new { Name = name, Passed = error == null, Error = error });
    Console.WriteLine((error == null ? "PASS " : "FAIL ") + name);
}
void Equal<T>(T actual, T expected)
{
    if (!EqualityComparer<T>.Default.Equals(actual, expected))
        throw new Exception($"Expected {expected}, got {actual}");
}
void Throws<T>(Action run) where T : Exception
{
    try { run(); } catch (T) { return; }
    throw new Exception("Expected " + typeof(T).Name);
}
try
{
    var store = new StorageUnityImpl();
    string prefs = Path.Combine(Application.persistentDataPath, "prefs");
    Check("persistent strings, Unicode, overwrite and empty value", () =>
    {
        store.SetString("player", "first");
        store.SetString("player", "\u65e5\u672c\u8a9e\n\u017c\u00f3\u0142\u0107");
        Equal(new StorageUnityImpl().GetString("player"), "\u65e5\u672c\u8a9e\n\u017c\u00f3\u0142\u0107");
        store.SetString("empty", "");
        Equal(store.GetString("empty", "fallback"), "");
    });
    Check("numbers survive Polish to English locale change", () =>
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pl-PL");
        store.SetFloat("volume", 1234.5f);
        store.SetInt("integer", int.MinValue);
        Equal(File.ReadAllText(Path.Combine(prefs, "volume")), "1234.5");
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        Equal(store.GetFloat("volume"), 1234.5f);
        Equal(store.GetInt("integer"), int.MinValue);
    });
    Check("legacy decimal comma is never treated as thousands", () =>
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        File.WriteAllText(Path.Combine(prefs, "legacy"), "1,25");
        Equal(store.GetFloat("legacy"), 1.25f);
        Equal(store.GetFloat("legacy", 9), 1.25f);
        File.WriteAllText(Path.Combine(prefs, "legacy"), "1,2,3");
        Throws<FormatException>(() => store.GetFloat("legacy"));
    });
    Check("legacy preferences fallback and deletion", () =>
    {
        PlayerPrefs.SetString("registry", "old");
        Equal(store.GetString("registry"), "old");
        store.SetString("registry", "new");
        Equal(store.GetString("registry"), "new");
        Equal(store.HasKey("registry"), true);
        store.DeleteKey("registry");
        Equal(store.HasKey("registry"), false);
        Equal(store.GetString("missing", "fallback"), "fallback");
        Equal(store.GetFloat("missing", 3), 3f);
        Equal(store.GetInt("missing", 4), 4);
    });
    Check("failed UTF-8 write leaves the previous profile intact", () =>
    {
        store.SetString("safe", "previous profile");
        Throws<EncoderFallbackException>(() => store.SetString("safe", "invalid\ud800"));
        Equal(File.ReadAllText(Path.Combine(prefs, "safe")), "previous profile");
        Equal(Directory.GetFiles(prefs, "*.tmp-*").Length, 0);
    });
    Check("failed replacement leaves the previous profile intact", () =>
    {
        store.SetString("locked", "previous profile");
        using (var handle = new FileStream(Path.Combine(prefs, "locked"), FileMode.Open, FileAccess.Read, FileShare.Read))
            Throws<IOException>(() => store.SetString("locked", "replacement"));
        Equal(File.ReadAllText(Path.Combine(prefs, "locked")), "previous profile");
        Equal(Directory.GetFiles(prefs, "*.tmp-*").Length, 0);
    });
    Check("keys cannot escape the preference directory", () =>
    {
        foreach (string key in new[] { "../escape", "..\\escape", "..", "C:\\escape", "/escape" })
            Throws<ArgumentException>(() => store.SetString(key, "unwanted"));
        Equal(File.Exists(Path.Combine(Application.persistentDataPath, "escape")), false);
    });
    Check("reset clears nonempty preferences and preserves neighboring data", () =>
    {
        string sibling = Path.Combine(root, "existing-user-profile");
        File.WriteAllText(sibling, "untouched");
        Directory.CreateDirectory(Path.Combine(prefs, "unrelated-directory"));
        File.WriteAllText(Path.Combine(prefs, "unrelated-directory", "keep"), "untouched");
        PlayerPrefs.SetString("old", "value");
        Equal(store.DeleteAll(), true);
        Equal(Directory.GetFiles(prefs).Length, 0);
        Equal(PlayerPrefs.HasKey("old"), false);
        Equal(File.ReadAllText(sibling), "untouched");
        Equal(File.ReadAllText(Path.Combine(prefs, "unrelated-directory", "keep")), "untouched");
        store.SetString("after-reset", "works");
        Equal(store.GetString("after-reset"), "works");
    });
}
finally
{
    CultureInfo.CurrentCulture = culture;
    Directory.Delete(root, true);
    PlayerPrefs.DeleteAll();
}
if (args.Length == 1)
    File.WriteAllText(args[0], JsonSerializer.Serialize(new { GeneratedUtc = DateTime.UtcNow, Boundary = "Real linked StorageUnityImpl; .NET 8 host filesystem; Unity path and PlayerPrefs test doubles", Checks = checks.Count, Failures = failed, Results = checks }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Storage checks: {checks.Count}; failures: {failed}");
return failed == 0 ? 0 : 1;
