
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateDatasetsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel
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
    public static class CreateDatasetsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateDatasetsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateDatasetsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}