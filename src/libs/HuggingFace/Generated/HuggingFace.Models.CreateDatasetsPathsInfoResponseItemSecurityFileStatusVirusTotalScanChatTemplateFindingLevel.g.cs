
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateDatasetsPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel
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
    public static class CreateDatasetsPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateDatasetsPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateDatasetsPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}