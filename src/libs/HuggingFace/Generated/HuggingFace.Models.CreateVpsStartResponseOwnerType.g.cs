
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsStartResponseOwnerType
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
    public static class CreateVpsStartResponseOwnerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsStartResponseOwnerType value)
        {
            return value switch
            {
                CreateVpsStartResponseOwnerType.Org => "org",
                CreateVpsStartResponseOwnerType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsStartResponseOwnerType? ToEnum(string value)
        {
            return value switch
            {
                "org" => CreateVpsStartResponseOwnerType.Org,
                "user" => CreateVpsStartResponseOwnerType.User,
                _ => null,
            };
        }
    }
}