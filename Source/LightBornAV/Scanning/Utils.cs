using System;

namespace LightBorn.Scanning
{
    internal sealed class Utils
    {
        public static string ConvertToHumanReadableSize(double bytes)
        {
            string[] sizeSuffixes = { "B", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };
            if (bytes < 1)
                return "0 B";
            int order = 0;
            while (bytes >= 1024 && order < sizeSuffixes.Length - 1)
            {
                order++;
                bytes /= 1024;
            }
            return $"{bytes:0.##} {sizeSuffixes[order]}";
        }
    }
}
