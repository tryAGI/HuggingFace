
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateDatasetsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel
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
    public static class CreateDatasetsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateDatasetsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateDatasetsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}