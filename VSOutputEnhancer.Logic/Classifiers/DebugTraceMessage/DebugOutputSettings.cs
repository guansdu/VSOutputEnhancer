using System;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace Balakin.VSOutputEnhancer.Logic.Classifiers.DebugTraceMessage
{
    public sealed class DebugOutputSettings
    {
        public const string DefaultWarnings = "WARN, WARNING";
        public const string DefaultErrors = "ERROR";
        private const string Key = @"Software\VSOutputEnhancer";
        private static volatile DebugOutputSettings current = Load();
        public static DebugOutputSettings Current => current;
        public static event Action ColorsChanged;

        public bool MatchAnywhere { get; }
        public string WarningKeywords { get; }
        public string ErrorKeywords { get; }
        public int? WarningColor { get; }
        public int? ErrorColor { get; }
        internal Regex SeverityPattern { get; }

        public DebugOutputSettings(bool matchAnywhere = true, string warningKeywords = DefaultWarnings,
            string errorKeywords = DefaultErrors, int? warningColor = null, int? errorColor = null)
        {
            MatchAnywhere = matchAnywhere;
            WarningKeywords = Normalize(warningKeywords);
            ErrorKeywords = Normalize(errorKeywords);
            WarningColor = warningColor;
            ErrorColor = errorColor;
            SeverityPattern = DebugTraceMessageParser.CreatePattern(this);
        }

        private static string Normalize(string keywords)
        {
            return string.Join(", ", (keywords ?? "").Split(',').Select(k => k.Trim().ToUpperInvariant())
                .Where(k => k.Length > 0).Distinct());
        }

        private static DebugOutputSettings Load()
        {
            using (var key = Registry.CurrentUser.OpenSubKey(Key))
            {
                return new DebugOutputSettings(
                    !Equals(key?.GetValue(nameof(MatchAnywhere)), 0),
                    key?.GetValue(nameof(WarningKeywords)) as string ?? DefaultWarnings,
                    key?.GetValue(nameof(ErrorKeywords)) as string ?? DefaultErrors,
                    key?.GetValue(nameof(WarningColor)) as int?,
                    key?.GetValue(nameof(ErrorColor)) as int?);
            }
        }

        public void Save()
        {
            using (var key = Registry.CurrentUser.CreateSubKey(Key))
            {
                key.SetValue(nameof(MatchAnywhere), MatchAnywhere ? 1 : 0);
                key.SetValue(nameof(WarningKeywords), WarningKeywords);
                key.SetValue(nameof(ErrorKeywords), ErrorKeywords);
                SaveColor(key, nameof(WarningColor), WarningColor);
                SaveColor(key, nameof(ErrorColor), ErrorColor);
            }

            var previous = current;
            current = this;
            if (WarningColor != previous.WarningColor || ErrorColor != previous.ErrorColor)
                ColorsChanged?.Invoke();
        }

        private static void SaveColor(RegistryKey key, string name, int? color)
        {
            if (color.HasValue)
                key.SetValue(name, color.Value);
            else
                key.DeleteValue(name, false);
        }
    }
}
