// utilla fixed new version (imcrab)
using BepInEx.Logging;

namespace Utilla.Tools
{
    internal static class Logging
    {
        public static void Info(object data) => Log(data, LogLevel.Info);

        public static void Message(object data) => Log(data, LogLevel.Message);

        public static void Warning(object data) => Log(data, LogLevel.Warning);

        public static void Error(object data) => Log(data, LogLevel.Error);

        private static void Log(object data, LogLevel level) => Plugin.Logger?.Log(level, data);
    }
}
