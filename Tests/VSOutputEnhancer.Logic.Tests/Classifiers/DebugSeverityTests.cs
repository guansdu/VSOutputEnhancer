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
        public void HighlightsEntireLine(String line, String classification)
        {
            var classifier = new DebugTraceMessageClassifier(new DebugTraceMessageParser());
            var span = (line + "\r\n").ToSnapshotSpan();
            var result = classifier.Classify(span, Substitute.For<IDispatcher>()).Single();
            result.Should().BeEquivalentTo(new ProcessedParsedData(new Span(0, line.Length), classification));
        }

        [Theory]
        [InlineData("ERRORS reported")]
        [InlineData("WARNED already")]
        [InlineData("Log mentions WARN: example")]
        public void IgnoresPartialAndEmbeddedSeverities(String line)
        {
            var parser = new DebugTraceMessageParser();
            parser.TryParse(line.ToSnapshotSpan(), out _).Should().BeFalse();
        }
    }
}
