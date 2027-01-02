
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsStopResponseOwnerType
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
    public static class CreateVpsStopResponseOwnerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsStopResponseOwnerType value)
        {
            return value switch
            {
                CreateVpsStopResponseOwnerType.Org => "org",
                CreateVpsStopResponseOwnerType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsStopResponseOwnerType? ToEnum(string value)
        {
            return value switch
            {
                "org" => CreateVpsStopResponseOwnerType.Org,
                "user" => CreateVpsStopResponseOwnerType.User,
                _ => null,
            };
        }
    }
}