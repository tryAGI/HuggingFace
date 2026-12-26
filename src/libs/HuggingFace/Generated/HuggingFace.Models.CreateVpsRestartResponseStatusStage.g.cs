
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsRestartResponseStatusStage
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
    public static class CreateVpsRestartResponseStatusStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsRestartResponseStatusStage value)
        {
            return value switch
            {
                CreateVpsRestartResponseStatusStage.Error => "ERROR",
                CreateVpsRestartResponseStatusStage.Pending => "PENDING",
                CreateVpsRestartResponseStatusStage.Running => "RUNNING",
                CreateVpsRestartResponseStatusStage.Stopped => "STOPPED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsRestartResponseStatusStage? ToEnum(string value)
        {
            return value switch
            {
                "ERROR" => CreateVpsRestartResponseStatusStage.Error,
                "PENDING" => CreateVpsRestartResponseStatusStage.Pending,
                "RUNNING" => CreateVpsRestartResponseStatusStage.Running,
                "STOPPED" => CreateVpsRestartResponseStatusStage.Stopped,
                _ => null,
            };
        }
    }
}