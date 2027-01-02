
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsRestartResponseOwnerType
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
    public static class CreateVpsRestartResponseOwnerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsRestartResponseOwnerType value)
        {
            return value switch
            {
                CreateVpsRestartResponseOwnerType.Org => "org",
                CreateVpsRestartResponseOwnerType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsRestartResponseOwnerType? ToEnum(string value)
        {
            return value switch
            {
                "org" => CreateVpsRestartResponseOwnerType.Org,
                "user" => CreateVpsRestartResponseOwnerType.User,
                _ => null,
            };
        }
    }
}