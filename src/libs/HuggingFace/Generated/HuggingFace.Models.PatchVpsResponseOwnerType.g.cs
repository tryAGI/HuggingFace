
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchVpsResponseOwnerType
    {
        /// <summary>
        ///
        /// </summary>
        Org,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchVpsResponseOwnerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchVpsResponseOwnerType value)
        {
            return value switch
            {
                PatchVpsResponseOwnerType.Org => "org",
                PatchVpsResponseOwnerType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchVpsResponseOwnerType? ToEnum(string value)
        {
            return value switch
            {
                "org" => PatchVpsResponseOwnerType.Org,
                "user" => PatchVpsResponseOwnerType.User,
                _ => null,
            };
        }
    }
}