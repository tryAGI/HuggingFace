
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetDatasetsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel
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
    public static class GetDatasetsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDatasetsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetDatasetsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetDatasetsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetDatasetsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDatasetsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetDatasetsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetDatasetsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetDatasetsTreeResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}