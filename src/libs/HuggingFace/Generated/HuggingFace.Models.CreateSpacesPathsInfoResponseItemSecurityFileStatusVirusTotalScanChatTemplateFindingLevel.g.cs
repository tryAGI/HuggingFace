
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateSpacesPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel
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
    public static class CreateSpacesPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpacesPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateSpacesPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateSpacesPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateSpacesPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpacesPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateSpacesPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateSpacesPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateSpacesPathsInfoResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}