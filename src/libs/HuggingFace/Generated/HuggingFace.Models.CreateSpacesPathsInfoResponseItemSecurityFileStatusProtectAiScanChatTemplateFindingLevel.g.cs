
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateSpacesPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel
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
    public static class CreateSpacesPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpacesPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateSpacesPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateSpacesPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateSpacesPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpacesPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateSpacesPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateSpacesPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateSpacesPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}