
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsDiskResponseOwnerType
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
    public static class CreateVpsDiskResponseOwnerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsDiskResponseOwnerType value)
        {
            return value switch
            {
                CreateVpsDiskResponseOwnerType.Org => "org",
                CreateVpsDiskResponseOwnerType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsDiskResponseOwnerType? ToEnum(string value)
        {
            return value switch
            {
                "org" => CreateVpsDiskResponseOwnerType.Org,
                "user" => CreateVpsDiskResponseOwnerType.User,
                _ => null,
            };
        }
    }
}