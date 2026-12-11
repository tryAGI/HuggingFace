
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetModelsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel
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
    public static class GetModelsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetModelsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetModelsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetModelsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetModelsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetModelsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetModelsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}