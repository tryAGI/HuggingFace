
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateSpacesPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel
    {
        /// <summary>
        ///
        /// </summary>
        Dangerous,
        /// <summary>
        ///
        /// </summary>
        Innocuous,
        /// <summary>
        ///
        /// </summary>
        Suspicious,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateSpacesPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpacesPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateSpacesPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateSpacesPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateSpacesPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpacesPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateSpacesPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateSpacesPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateSpacesPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}