
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsStopResponseStatusStage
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
    public static class CreateVpsStopResponseStatusStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsStopResponseStatusStage value)
        {
            return value switch
            {
                CreateVpsStopResponseStatusStage.Error => "ERROR",
                CreateVpsStopResponseStatusStage.Pending => "PENDING",
                CreateVpsStopResponseStatusStage.Running => "RUNNING",
                CreateVpsStopResponseStatusStage.Stopped => "STOPPED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsStopResponseStatusStage? ToEnum(string value)
        {
            return value switch
            {
                "ERROR" => CreateVpsStopResponseStatusStage.Error,
                "PENDING" => CreateVpsStopResponseStatusStage.Pending,
                "RUNNING" => CreateVpsStopResponseStatusStage.Running,
                "STOPPED" => CreateVpsStopResponseStatusStage.Stopped,
                _ => null,
            };
        }
    }
}