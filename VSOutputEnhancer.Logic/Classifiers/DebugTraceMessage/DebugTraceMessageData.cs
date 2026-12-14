using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.Text;

namespace Balakin.VSOutputEnhancer.Logic.Classifiers.DebugTraceMessage
{
    public class DebugTraceMessageData : ParsedData
    {
        // TODO: Refactor ParsedData builder to get rid of this constructor
        public DebugTraceMessageData()
        {
        }

        public DebugTraceMessageData(ParsedValue<String> source, ParsedValue<TraceEventType> type, ParsedValue<Int32> id, ParsedValue<String> message, ParsedValue<String> prettyMessage)
        {
            Source = source;
            Type = type;
            Id = id;
            Message = message;
            PrettyMessage = prettyMessage;
        }

        protected override void Fill(Match match, Span originalSpan)
        {
            var error = match.Groups["Error"];
            var keyword = error.Success ? error : match.Groups["Warning"];
            if (keyword.Success)
            {
                var severity = error.Success ? TraceEventType.Error : TraceEventType.Warning;
                Type = new ParsedValue<TraceEventType>(severity,
                    new Span(originalSpan.Start + keyword.Index, keyword.Length));
            }
        }

        // This properties filled using reflection
        // ReSharper disable UnusedAutoPropertyAccessor.Local
        public ParsedValue<String> Source { get; private set; }
        public ParsedValue<TraceEventType> Type { get; private set; }
        public ParsedValue<Int32> Id { get; private set; }
        public ParsedValue<String> Message { get; private set; }
        public ParsedValue<String> PrettyMessage { get; private set; }
        // ReSharper restore UnusedAutoPropertyAccessor.Local
    }
}
