
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetSpacesTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel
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
    public static class GetSpacesTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSpacesTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel value)
        {
            return value switch
            {
                GetSpacesTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Dangerous => "dangerous",
                GetSpacesTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Innocuous => "innocuous",
                GetSpacesTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Suspicious => "suspicious",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSpacesTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel? ToEnum(string value)
        {
            return value switch
            {
                "dangerous" => GetSpacesTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Dangerous,
                "innocuous" => GetSpacesTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Innocuous,
                "suspicious" => GetSpacesTreeResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel.Suspicious,
                _ => null,
            };
        }
    }
}