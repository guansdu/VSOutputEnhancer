using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.VisualStudio.Text;

namespace Balakin.VSOutputEnhancer.Logic.Tests.Classifiers.TestCases.DebugTraceMessage
{
    [ExcludeFromCodeCoverage]
    public class D3D12Warning : TestCaseBase
    {
        private const String Line = "D3D12 WARNING: Resource state mismatch [ STATE_CREATION WARNING #123 ]";
        public override String Input => Line + "\r\n";
        public override ProcessedParsedData ExpectedResult =>
            new ProcessedParsedData(new Span(0, Line.Length), ClassificationType.DebugTraceWarning);
    }

    [ExcludeFromCodeCoverage]
    public class D3D12Error : TestCaseBase
    {
        public override String Input => "D3D12 ERROR: Invalid resource";
        public override ProcessedParsedData ExpectedResult =>
            new ProcessedParsedData(new Span(0, Input.Length), ClassificationType.DebugTraceError);
    }

    [ExcludeFromCodeCoverage]
    public class D3D12WarningWithoutColon : TestCaseBase
    {
        private const String Line = "D3D12 WARNING Resource state mismatch";
        public override String Input => Line + "\r\n";
        public override ProcessedParsedData ExpectedResult =>
            new ProcessedParsedData(new Span(0, Line.Length), ClassificationType.DebugTraceWarning);
    }

    [ExcludeFromCodeCoverage]
    public class D3D12ErrorWithoutColon : TestCaseBase
    {
        public override String Input => "D3D12 ERROR Invalid resource";
        public override ProcessedParsedData ExpectedResult =>
            new ProcessedParsedData(new Span(0, Input.Length), ClassificationType.DebugTraceError);
    }

    [ExcludeFromCodeCoverage]
    public class D3D12PartialSeverity : TestCaseBase
    {
        public override String Input => "D3D12 WARNINGS summary\r\n";
        public override ProcessedParsedData ExpectedResult => null;
    }

    [ExcludeFromCodeCoverage]
    public class EmbeddedD3D12Warning : TestCaseBase
    {
        private const String Line = "Log mentions D3D12 WARNING: example";
        public override String Input => Line + "\r\n";
        public override ProcessedParsedData ExpectedResult =>
            new ProcessedParsedData(new Span(0, Line.Length), ClassificationType.DebugTraceWarning);
    }
}
