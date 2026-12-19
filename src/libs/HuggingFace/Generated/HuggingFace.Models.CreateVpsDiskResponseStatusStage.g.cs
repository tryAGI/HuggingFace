
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsDiskResponseStatusStage
    {
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Running,
        /// <summary>
        ///
        /// </summary>
        Stopped,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateVpsDiskResponseStatusStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsDiskResponseStatusStage value)
        {
            return value switch
            {
                CreateVpsDiskResponseStatusStage.Error => "ERROR",
                CreateVpsDiskResponseStatusStage.Pending => "PENDING",
                CreateVpsDiskResponseStatusStage.Running => "RUNNING",
                CreateVpsDiskResponseStatusStage.Stopped => "STOPPED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsDiskResponseStatusStage? ToEnum(string value)
        {
            return value switch
            {
                "ERROR" => CreateVpsDiskResponseStatusStage.Error,
                "PENDING" => CreateVpsDiskResponseStatusStage.Pending,
                "RUNNING" => CreateVpsDiskResponseStatusStage.Running,
                "STOPPED" => CreateVpsDiskResponseStatusStage.Stopped,
                _ => null,
            };
        }
    }
}