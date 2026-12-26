
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsResponseStatusStage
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
    public static class CreateVpsResponseStatusStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsResponseStatusStage value)
        {
            return value switch
            {
                CreateVpsResponseStatusStage.Error => "ERROR",
                CreateVpsResponseStatusStage.Pending => "PENDING",
                CreateVpsResponseStatusStage.Running => "RUNNING",
                CreateVpsResponseStatusStage.Stopped => "STOPPED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsResponseStatusStage? ToEnum(string value)
        {
            return value switch
            {
                "ERROR" => CreateVpsResponseStatusStage.Error,
                "PENDING" => CreateVpsResponseStatusStage.Pending,
                "RUNNING" => CreateVpsResponseStatusStage.Running,
                "STOPPED" => CreateVpsResponseStatusStage.Stopped,
                _ => null,
            };
        }
    }
}