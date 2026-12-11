
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateDatasetsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel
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
    public static class CreateDatasetsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateDatasetsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Dangerous => "dangerous",
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Innocuous => "innocuous",
                CreateDatasetsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateDatasetsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => CreateDatasetsPathsInfoResponseItemSecurityFileStatusJFrogScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}