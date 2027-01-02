
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetSpacesTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel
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
    public static class GetSpacesTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSpacesTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetSpacesTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetSpacesTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetSpacesTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSpacesTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetSpacesTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetSpacesTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetSpacesTreeResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}