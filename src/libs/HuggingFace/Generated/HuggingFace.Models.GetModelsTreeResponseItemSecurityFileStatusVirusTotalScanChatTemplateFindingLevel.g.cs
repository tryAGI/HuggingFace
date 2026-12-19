
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetModelsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel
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
    public static class GetModelsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetModelsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetModelsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetModelsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetModelsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetModelsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetModelsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}