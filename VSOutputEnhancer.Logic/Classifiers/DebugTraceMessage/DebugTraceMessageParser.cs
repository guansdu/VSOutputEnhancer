using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.Text;

namespace Balakin.VSOutputEnhancer.Logic.Classifiers.DebugTraceMessage
{
    [Export(typeof(IParser<DebugTraceMessageData>))]
    public class DebugTraceMessageParser : IParser<DebugTraceMessageData>
    {
        private readonly Func<DebugOutputSettings> settings;

        public DebugTraceMessageParser() : this(() => DebugOutputSettings.Current)
        {
        }

        public DebugTraceMessageParser(Func<DebugOutputSettings> settings)
        {
            this.settings = settings;
        }

        internal static Regex CreatePattern(DebugOutputSettings options)
        {
            var prefix = options.MatchAnywhere ? @"[^\r\n]*?(?<!\w)" : "";
            var suffix = options.MatchAnywhere ? @"(?!\w):?" : @"(?::|(?=\s|\z))";
            var errors = Alternatives(options.ErrorKeywords);
            var warnings = Alternatives(options.WarningKeywords);
            return new Regex(@"^(?<PrettyMessage>" + prefix + @"(?:(?<Source>D3D12) )?" +
                $"(?:(?<Error>{errors})|(?<Warning>{warnings}))" + suffix +
                @"[ \t]*(?<Message>[^\r\n]*))(?:\r?\n)?\z");
        }

        private static string Alternatives(string keywords)
        {
            if (keywords.Length == 0)
                return "(?!)"; // An empty list disables this severity.
            return string.Join("|", keywords.Split(',').Select(k => k.Trim())
                .OrderByDescending(k => k.Length).Select(Regex.Escape));
        }

        public Boolean TryParse(SnapshotSpan span, out DebugTraceMessageData result)
        {
            result = null;
            var text = span.GetText();
            var severityMatch = settings().SeverityPattern.Match(text);
            if (severityMatch.Success)
            {
                result = ParsedData.Create<DebugTraceMessageData>(severityMatch, span.Span);
                return true;
            }

            var allTraceEventTypes = String.Join("|", Enum.GetNames(typeof(TraceEventType)));
            var regex = $"^(?<Source>.*) (?<PrettyMessage>(?<Type>{allTraceEventTypes}): (?<Id>\\d+) : (?<Message>.*))\r\n$";
            var match = Regex.Match(text, regex, RegexOptions.Compiled);
            if (!match.Success)
            {
                return false;
            }

            result = ParsedData.Create<DebugTraceMessageData>(match, span.Span);
            return true;
        }
    }
}
