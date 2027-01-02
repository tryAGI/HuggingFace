
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateModelsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel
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
    public static class CreateModelsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateModelsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateModelsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateModelsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateModelsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateModelsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateModelsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateModelsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateModelsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}