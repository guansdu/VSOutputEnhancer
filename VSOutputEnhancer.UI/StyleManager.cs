using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Reflection;
using System.Windows.Media;
using Balakin.VSOutputEnhancer.Logic;
using Balakin.VSOutputEnhancer.Logic.Classifiers.DebugTraceMessage;
using Microsoft.VisualStudio.Text.Classification;
using Newtonsoft.Json;

namespace Balakin.VSOutputEnhancer.UI
{
    [Export(typeof(IStyleManager))]
    public class StyleManager : IStyleManager
    {
        private readonly IEnvironmentService environmentService;
        private readonly Lazy<IDictionary<String, FormatDefinitionStyle>> styles;
        private readonly Func<DebugOutputSettings> settings;

        [ImportingConstructor]
        public StyleManager(IEnvironmentService environmentService, IClassificationFormatMapService maps,
            IClassificationTypeRegistryService types) : this(environmentService, () => DebugOutputSettings.Current)
        {
            DebugOutputSettings.ColorsChanged += () =>
            {
                var map = maps.GetClassificationFormatMap("output");
                UpdateColor(map, types.GetClassificationType(ClassificationType.DebugTraceWarning));
                UpdateColor(map, types.GetClassificationType(ClassificationType.DebugTraceError));
            };
        }

        public StyleManager(IEnvironmentService environmentService, Func<DebugOutputSettings> settings)
        {
            this.environmentService = environmentService;
            this.settings = settings;
            styles = new Lazy<IDictionary<String, FormatDefinitionStyle>>(LoadColorsFromResources);
        }

        private void UpdateColor(IClassificationFormatMap map, IClassificationType type)
        {
            var color = GetStyleForClassificationType(type.Classification).ForegroundColor;
            if (color.HasValue)
                map.SetExplicitTextProperties(type, map.GetExplicitTextProperties(type).SetForeground(color.Value));
        }

        public FormatDefinitionStyle GetStyleForClassificationType(String classificationType)
        {
            var style = GetThemeStyleForClassificationType(classificationType);
            int? color = null;
            if (classificationType == ClassificationType.DebugTraceWarning)
                color = settings().WarningColor;
            else if (classificationType == ClassificationType.DebugTraceError)
                color = settings().ErrorColor;

            if (color.HasValue)
            {
                var argb = color.Value;
                style.ForegroundColor = Color.FromArgb((byte)(argb >> 24), (byte)(argb >> 16),
                    (byte)(argb >> 8), (byte)argb);
            }
            return style;
        }

        public FormatDefinitionStyle GetThemeStyleForClassificationType(String classificationType)
        {
            styles.Value.TryGetValue(classificationType, out var style);
            return style;
        }

        private IDictionary<String, FormatDefinitionStyle> LoadColorsFromResources()
        {
            var theme = environmentService.GetTheme();
            var file = Path.Combine(GetExtensionRootPath(), "Themes", theme + "Theme.json");
            if (File.Exists(file))
            {
                var content = File.ReadAllText(file);
                try
                {
                    return JsonConvert.DeserializeObject<Dictionary<String, FormatDefinitionStyle>>(content);
                }
                catch (JsonSerializationException)
                {
                    return GetDefaultStyles();
                }
            }

            return GetDefaultStyles();
        }

        private String GetExtensionRootPath()
        {
            var codeBase = Assembly.GetExecutingAssembly().CodeBase;
            var uri = new UriBuilder(codeBase);
            var assemblyPath = Uri.UnescapeDataString(uri.Path);
            return Path.GetDirectoryName(assemblyPath);
        }

        private IDictionary<String, FormatDefinitionStyle> GetDefaultStyles()
        {
            return new Dictionary<String, FormatDefinitionStyle>();
        }
    }
}
