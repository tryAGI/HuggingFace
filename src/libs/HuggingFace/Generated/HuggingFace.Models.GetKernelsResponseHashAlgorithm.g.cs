
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetKernelsResponseHashAlgorithm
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
    public static class GetKernelsResponseHashAlgorithmExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetKernelsResponseHashAlgorithm value)
        {
            return value switch
            {
                GetKernelsResponseHashAlgorithm.Sha1 => "sha1",
                GetKernelsResponseHashAlgorithm.Sha256 => "sha256",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetKernelsResponseHashAlgorithm? ToEnum(string value)
        {
            return value switch
            {
                "sha1" => GetKernelsResponseHashAlgorithm.Sha1,
                "sha256" => GetKernelsResponseHashAlgorithm.Sha256,
                _ => null,
            };
        }
    }
}