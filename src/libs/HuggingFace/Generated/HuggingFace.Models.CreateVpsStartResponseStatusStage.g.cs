
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsStartResponseStatusStage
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
    public static class CreateVpsStartResponseStatusStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsStartResponseStatusStage value)
        {
            return value switch
            {
                CreateVpsStartResponseStatusStage.Error => "ERROR",
                CreateVpsStartResponseStatusStage.Pending => "PENDING",
                CreateVpsStartResponseStatusStage.Running => "RUNNING",
                CreateVpsStartResponseStatusStage.Stopped => "STOPPED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsStartResponseStatusStage? ToEnum(string value)
        {
            return value switch
            {
                "ERROR" => CreateVpsStartResponseStatusStage.Error,
                "PENDING" => CreateVpsStartResponseStatusStage.Pending,
                "RUNNING" => CreateVpsStartResponseStatusStage.Running,
                "STOPPED" => CreateVpsStartResponseStatusStage.Stopped,
                _ => null,
            };
        }
    }
}