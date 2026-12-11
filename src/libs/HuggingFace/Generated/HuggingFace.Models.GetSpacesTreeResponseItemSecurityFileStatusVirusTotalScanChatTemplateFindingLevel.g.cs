
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetSpacesTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel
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
    public static class GetSpacesTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSpacesTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetSpacesTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetSpacesTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetSpacesTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSpacesTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetSpacesTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetSpacesTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetSpacesTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}