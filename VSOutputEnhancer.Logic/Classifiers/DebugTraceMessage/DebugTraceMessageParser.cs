using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.Text;

namespace Balakin.VSOutputEnhancer.Logic.Classifiers.DebugTraceMessage
{
    [Export(typeof(IParser<DebugTraceMessageData>))]
    public class DebugTraceMessageParser : IParser<DebugTraceMessageData>
    {
        private static readonly Regex SeverityMessage = new Regex(
            @"^(?<PrettyMessage>(?:(?<Source>D3D12) )?(?:(?<Type>WARNING|ERROR)|(?<Warn>WARN))(?::|(?=\s|\z))[ \t]*(?<Message>[^\r\n]*))(?:\r?\n)?\z",
            RegexOptions.Compiled);

        public Boolean TryParse(SnapshotSpan span, out DebugTraceMessageData result)
        {
            result = null;
            var text = span.GetText();
            var severityMatch = SeverityMessage.Match(text);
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
