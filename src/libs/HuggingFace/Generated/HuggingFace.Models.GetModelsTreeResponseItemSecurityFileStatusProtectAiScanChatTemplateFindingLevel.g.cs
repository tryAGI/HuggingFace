
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetModelsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel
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
    public static class GetModelsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetModelsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetModelsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetModelsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetModelsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetModelsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetModelsTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}