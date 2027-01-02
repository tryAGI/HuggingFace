
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateSpacesPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel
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
    public static class CreateSpacesPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpacesPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateSpacesPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateSpacesPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateSpacesPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpacesPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateSpacesPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateSpacesPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateSpacesPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}