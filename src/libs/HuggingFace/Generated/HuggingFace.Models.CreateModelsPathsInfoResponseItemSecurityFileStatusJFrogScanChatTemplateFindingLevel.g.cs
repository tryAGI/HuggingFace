
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateModelsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel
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
    public static class CreateModelsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateModelsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateModelsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateModelsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateModelsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateModelsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateModelsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateModelsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateModelsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}