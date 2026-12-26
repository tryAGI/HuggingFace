
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetDatasetsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel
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
    public static class GetDatasetsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetDatasetsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetDatasetsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetDatasetsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetDatasetsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetDatasetsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetDatasetsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetDatasetsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetDatasetsTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}