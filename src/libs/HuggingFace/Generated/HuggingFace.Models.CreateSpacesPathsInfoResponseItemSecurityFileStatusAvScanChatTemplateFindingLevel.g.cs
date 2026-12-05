
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateSpacesPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel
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
    public static class CreateSpacesPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpacesPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateSpacesPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateSpacesPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateSpacesPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpacesPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateSpacesPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateSpacesPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateSpacesPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}