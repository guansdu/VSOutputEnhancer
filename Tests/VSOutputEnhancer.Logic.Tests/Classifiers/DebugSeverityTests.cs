using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Balakin.VSOutputEnhancer.Logic.Classifiers.DebugTraceMessage;
using Balakin.VSOutputEnhancer.Tests.Base;
using FluentAssertions;
using Microsoft.VisualStudio.Text;
using NSubstitute;
using Xunit;

namespace Balakin.VSOutputEnhancer.Logic.Tests.Classifiers
{
    [ExcludeFromCodeCoverage]
    public class DebugSeverityTests
    {
        [Theory]
        [InlineData("WARN: Low memory", ClassificationType.DebugTraceWarning)]
        [InlineData("WARN Low memory", ClassificationType.DebugTraceWarning)]
        [InlineData("ERROR: Failed", ClassificationType.DebugTraceError)]
        [InlineData("ERROR Failed", ClassificationType.DebugTraceError)]
        [InlineData("D3D12 WARN: Low memory", ClassificationType.DebugTraceWarning)]
        [InlineData("WARN", ClassificationType.DebugTraceWarning)]
        [InlineData("ERROR", ClassificationType.DebugTraceError)]
        [InlineData("Log mentions WARN: example", ClassificationType.DebugTraceWarning)]
        [InlineData("  [Renderer] [WARNING] Low memory", ClassificationType.DebugTraceWarning)]
        [InlineData("12:30:00 ERROR: Failed", ClassificationType.DebugTraceError)]
        [InlineData("Status=ERROR", ClassificationType.DebugTraceError)]
        [InlineData("Log: WARN followed by ERROR", ClassificationType.DebugTraceWarning)]
        public void HighlightsEntireLine(String line, String classification)
        {
            var classifier = new DebugTraceMessageClassifier(new DebugTraceMessageParser(() => new DebugOutputSettings()));
            var span = (line + "\r\n").ToSnapshotSpan();
            var result = classifier.Classify(span, Substitute.For<IDispatcher>()).Single();
            result.Should().BeEquivalentTo(new ProcessedParsedData(new Span(0, line.Length), classification));
        }

        [Theory]
        [InlineData("ERRORS reported")]
        [InlineData("WARNED already")]
        [InlineData("Log: PREWARN MYERROR ERROR_CODE")]
        [InlineData("Log: warn warning error")]
        [InlineData("Log: Warn Warning Error")]
        public void IgnoresPartialAndNonUppercaseSeverities(String line)
        {
            var parser = new DebugTraceMessageParser(() => new DebugOutputSettings());
            parser.TryParse(line.ToSnapshotSpan(), out _).Should().BeFalse();
        }

        [Theory]
        [InlineData("Log: WARN low memory")]
        [InlineData("  WARNING: Low memory")]
        [InlineData("Log: D3D12 ERROR: Failed")]
        [InlineData("ERROR[123]")]
        public void AppliesChangesToExistingParser(String line)
        {
            var options = new DebugOutputSettings();
            var parser = new DebugTraceMessageParser(() => options);
            var span = line.ToSnapshotSpan();
            parser.TryParse(span, out _).Should().BeTrue();
            options = new DebugOutputSettings(false);
            parser.TryParse(span, out _).Should().BeFalse();
            options = new DebugOutputSettings();
            parser.TryParse(span, out _).Should().BeTrue();
        }

        [Theory]
        [InlineData("WARN: Low memory")]
        [InlineData("WARNING Low memory")]
        [InlineData("ERROR: Failed")]
        [InlineData("D3D12 ERROR Invalid resource")]
        [InlineData("App.exe Warning: 0 : Trace message\r\n")]
        public void PreservesOriginalMatchesWhenDisabled(String line)
        {
            var parser = new DebugTraceMessageParser(() => new DebugOutputSettings(false));
            parser.TryParse(line.ToSnapshotSpan(), out _).Should().BeTrue();
        }

        [Theory]
        [InlineData("D3D12 ALERT: example", ClassificationType.DebugTraceWarning)]
        [InlineData("[NOTICE] example", ClassificationType.DebugTraceWarning)]
        [InlineData("Log: FAIL+ now", ClassificationType.DebugTraceError)]
        [InlineData("Log: FATAL", ClassificationType.DebugTraceError)]
        public void CustomKeywordsReplaceDefaults(String line, String expected)
        {
            var options = new DebugOutputSettings();
            var parser = new DebugTraceMessageParser(() => options);
            var span = line.ToSnapshotSpan();
            parser.TryParse(span, out _).Should().BeFalse();
            options = new DebugOutputSettings(true, " alert, NOTICE, , ALERT", "FAIL+, FATAL");
            var classifier = new DebugTraceMessageClassifier(parser);
            classifier.Classify(span, Substitute.For<IDispatcher>()).Single().ClassificationName.Should().Be(expected);
            foreach (var ignored in new[] { "WARN", "WARNING", "ERROR", "alert", "Fail+", "FAIL", "PREALERT" })
                parser.TryParse(ignored.ToSnapshotSpan(), out _).Should().BeFalse();
        }

        [Fact]
        public void EmptyListsDisableKeywordMatchingIndependently()
        {
            var options = new DebugOutputSettings(false, "", "FATAL");
            var parser = new DebugTraceMessageParser(() => options);
            parser.TryParse("WARN: low".ToSnapshotSpan(), out _).Should().BeFalse();
            parser.TryParse("FATAL: failed".ToSnapshotSpan(), out _).Should().BeTrue();
            parser.TryParse("Log: FATAL".ToSnapshotSpan(), out _).Should().BeFalse();
            options = new DebugOutputSettings(true, "ALERT", "");
            parser.TryParse("Log: ALERT".ToSnapshotSpan(), out _).Should().BeTrue();
            parser.TryParse("ERROR".ToSnapshotSpan(), out _).Should().BeFalse();
            parser.TryParse("ordinary text".ToSnapshotSpan(), out _).Should().BeFalse();
        }
    }
}
