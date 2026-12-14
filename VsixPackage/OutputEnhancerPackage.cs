using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using Balakin.VSOutputEnhancer.Logic;
using Balakin.VSOutputEnhancer.Logic.Classifiers.DebugTraceMessage;
using Balakin.VSOutputEnhancer.UI;
using Microsoft.VisualStudio.ComponentModelHost;
using Microsoft.VisualStudio.Shell;

namespace Balakin.VSOutputEnhancer.VsixPackage
{
    [PackageRegistration(UseManagedResourcesOnly = true)]
    [ProvideOptionPage(typeof(DebugOutputPage), "Output Enhancer", "Debug Output", 101, 102, false)]
    [Guid("C8AB5104-1D42-41C0-B8D8-D43A664BF592")]
    public sealed class OutputEnhancerPackage : Package
    {
    }

    [Guid("3A2AA1D0-EC1D-48B6-BE0E-F3D272B331E5")]
    public sealed class DebugOutputPage : DialogPage
    {
        [Category("Highlighting")]
        [DisplayName("Match warnings and errors anywhere in a line")]
        [Description("Match uppercase keywords anywhere. Turn off to match only at the start of a line or after an initial D3D12 prefix.")]
        [DefaultValue(true)]
        public bool MatchAnywhere { get; set; } = true;

        private const string KeywordHelp = "Comma-separated keywords. Matching is uppercase only. Clear the list to disable these keyword matches.";
        private const string ColorHelp = "Foreground color for Debug output. Clear the value or enter Theme default to follow the current theme.";

        [Category("Keywords"), DisplayName("Warning keywords"), Description(KeywordHelp)]
        [DefaultValue(DebugOutputSettings.DefaultWarnings)]
        public string WarningKeywords { get; set; } = DebugOutputSettings.DefaultWarnings;

        [Category("Keywords"), DisplayName("Error keywords"), Description(KeywordHelp)]
        [DefaultValue(DebugOutputSettings.DefaultErrors)]
        public string ErrorKeywords { get; set; } = DebugOutputSettings.DefaultErrors;

        [Category("Colors"), DisplayName("Warning color"), Description(ColorHelp)]
        [DefaultValue(typeof(Color), "")]
        [TypeConverter(typeof(ThemeColorConverter))]
        [Editor(typeof(ThemeColorEditor), typeof(UITypeEditor))]
        public Color WarningColor { get; set; }

        [Category("Colors"), DisplayName("Error color"), Description(ColorHelp)]
        [DefaultValue(typeof(Color), "")]
        [TypeConverter(typeof(ThemeColorConverter))]
        [Editor(typeof(ThemeColorEditor), typeof(UITypeEditor))]
        public Color ErrorColor { get; set; }

        public override void LoadSettingsFromStorage()
        {
            var settings = DebugOutputSettings.Current;
            MatchAnywhere = settings.MatchAnywhere;
            WarningKeywords = settings.WarningKeywords;
            ErrorKeywords = settings.ErrorKeywords;
            WarningColor = FromArgb(settings.WarningColor);
            ErrorColor = FromArgb(settings.ErrorColor);
        }

        public override void SaveSettingsToStorage()
        {
            var settings = new DebugOutputSettings(MatchAnywhere, WarningKeywords, ErrorKeywords,
                ToArgb(WarningColor), ToArgb(ErrorColor));
            settings.Save();
            WarningKeywords = settings.WarningKeywords;
            ErrorKeywords = settings.ErrorKeywords;
        }

        private static Color FromArgb(int? value) => value.HasValue ? Color.FromArgb(value.Value) : Color.Empty;
        private static int? ToArgb(Color color) => color.IsEmpty ? (int?)null : color.ToArgb();

        internal Color GetThemeColor(string propertyName)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            var componentModel = GetService(typeof(SComponentModel)) as IComponentModel;
            var styleManager = componentModel?.GetService<IStyleManager>();
            var classification = propertyName == nameof(WarningColor)
                ? ClassificationType.DebugTraceWarning
                : ClassificationType.DebugTraceError;
            var color = styleManager?.GetThemeStyleForClassificationType(classification).ForegroundColor;
            return color is System.Windows.Media.Color value
                ? Color.FromArgb(value.A, value.R, value.G, value.B)
                : Color.Empty;
        }
    }

    internal sealed class ThemeColorConverter : ColorConverter
    {
        private const string ThemeDefault = "Theme default";

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value,
            Type destinationType)
        {
            if (destinationType == typeof(string) && value is Color color && color.IsEmpty)
                return ThemeDefault;

            return base.ConvertTo(context, culture, value, destinationType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value is string text && string.Equals(text.Trim(), ThemeDefault, StringComparison.OrdinalIgnoreCase))
                return Color.Empty;

            return base.ConvertFrom(context, culture, value);
        }
    }

    internal sealed class ThemeColorEditor : ColorEditor
    {
        public override void PaintValue(PaintValueEventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            var color = e.Value is Color value ? value : Color.Empty;
            if (color.IsEmpty && e.Context?.Instance is DebugOutputPage page)
            {
                var themeColor = page.GetThemeColor(e.Context.PropertyDescriptor.Name);
                base.PaintValue(new PaintValueEventArgs(e.Context, themeColor, e.Graphics, e.Bounds));
                return;
            }

            base.PaintValue(e);
        }
    }
}
