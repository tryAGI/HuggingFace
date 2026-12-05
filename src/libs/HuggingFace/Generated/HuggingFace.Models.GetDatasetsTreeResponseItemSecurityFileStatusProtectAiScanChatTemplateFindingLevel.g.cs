
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetDatasetsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel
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
    public static class GetDatasetsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDatasetsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetDatasetsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetDatasetsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetDatasetsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDatasetsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetDatasetsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetDatasetsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetDatasetsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}