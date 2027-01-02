
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateModelsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel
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
    public static class CreateModelsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateModelsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateModelsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateModelsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateModelsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateModelsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateModelsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateModelsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateModelsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}