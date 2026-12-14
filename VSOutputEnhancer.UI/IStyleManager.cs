namespace Balakin.VSOutputEnhancer.UI
{
    public interface IStyleManager
    {
        FormatDefinitionStyle GetStyleForClassificationType(System.String classificationType);
        FormatDefinitionStyle GetThemeStyleForClassificationType(System.String classificationType);
    }
}
