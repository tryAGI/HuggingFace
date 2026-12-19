
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetDatasetsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel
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
    public static class GetDatasetsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDatasetsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetDatasetsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetDatasetsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetDatasetsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDatasetsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetDatasetsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetDatasetsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetDatasetsTreeResponseItemSecurityFileStatusVirusTotalScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}