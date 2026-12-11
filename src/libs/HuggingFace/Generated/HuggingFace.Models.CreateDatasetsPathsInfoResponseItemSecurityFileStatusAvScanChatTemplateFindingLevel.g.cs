
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateDatasetsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel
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
    public static class CreateDatasetsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateDatasetsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateDatasetsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusAvScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}