
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetVpsResponseItemOwnerType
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
    public static class GetVpsResponseItemOwnerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetVpsResponseItemOwnerType value)
        {
            return value switch
            {
                GetVpsResponseItemOwnerType.Org => "org",
                GetVpsResponseItemOwnerType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetVpsResponseItemOwnerType? ToEnum(string value)
        {
            return value switch
            {
                "org" => GetVpsResponseItemOwnerType.Org,
                "user" => GetVpsResponseItemOwnerType.User,
                _ => null,
            };
        }
    }
}