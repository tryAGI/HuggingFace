
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetModelsTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel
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
    public static class GetModelsTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelsTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetModelsTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetModelsTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetModelsTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelsTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetModelsTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetModelsTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetModelsTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}