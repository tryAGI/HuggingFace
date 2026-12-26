
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetModelsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel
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
    public static class GetModelsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetModelsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetModelsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetModelsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetModelsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetModelsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetModelsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}