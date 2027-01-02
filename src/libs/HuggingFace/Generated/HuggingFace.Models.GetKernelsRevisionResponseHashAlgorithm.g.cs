
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetKernelsRevisionResponseHashAlgorithm
    {
        /// <summary>
        ///
        /// </summary>
        Sha1,
        /// <summary>
        ///
        /// </summary>
        Sha256,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetKernelsRevisionResponseHashAlgorithmExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetKernelsRevisionResponseHashAlgorithm value)
        {
            return value switch
            {
                GetKernelsRevisionResponseHashAlgorithm.Sha1 => "sha1",
                GetKernelsRevisionResponseHashAlgorithm.Sha256 => "sha256",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetKernelsRevisionResponseHashAlgorithm? ToEnum(string value)
        {
            return value switch
            {
                "sha1" => GetKernelsRevisionResponseHashAlgorithm.Sha1,
                "sha256" => GetKernelsRevisionResponseHashAlgorithm.Sha256,
                _ => null,
            };
        }
    }
}