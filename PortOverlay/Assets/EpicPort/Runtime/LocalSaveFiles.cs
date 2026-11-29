using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace EpicPort.Storage
{
    public static class LocalSaveFiles
    {
        public static string PathForKey(string directory, string key)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            if (key == "." || key == ".." || Path.IsPathRooted(key) ||
                key.IndexOfAny(new[] { '/', '\\', ':', '\0' }) >= 0)
                throw new ArgumentException("A save key must be a single filename.", nameof(key));
            return Path.Combine(directory, key);
        }

        public static float ParseFloat(string text)
        {
            float value;
            if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return value;
            if (float.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)) return value;
            // Legacy PC writes used decimal commas without grouping digits.
            return float.Parse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        public static void WriteText(string path, string value)
        {
            string temporary = path + ".tmp-" + Guid.NewGuid().ToString("N");
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    using (var writer = new StreamWriter(stream, new UTF8Encoding(false, true), 4096, true))
                    {
                        writer.Write(value);
                        writer.Flush();
                    }
                    stream.Flush(true);
                }
                // Target runtime must support atomic replacement; never delete the old save as a fallback.
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            finally
            {
                if (File.Exists(temporary)) File.Delete(temporary);
            }
        }
    }
}
