
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchVpsResponseStatusStage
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
    public static class PatchVpsResponseStatusStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchVpsResponseStatusStage value)
        {
            return value switch
            {
                PatchVpsResponseStatusStage.Error => "ERROR",
                PatchVpsResponseStatusStage.Pending => "PENDING",
                PatchVpsResponseStatusStage.Running => "RUNNING",
                PatchVpsResponseStatusStage.Stopped => "STOPPED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchVpsResponseStatusStage? ToEnum(string value)
        {
            return value switch
            {
                "ERROR" => PatchVpsResponseStatusStage.Error,
                "PENDING" => PatchVpsResponseStatusStage.Pending,
                "RUNNING" => PatchVpsResponseStatusStage.Running,
                "STOPPED" => PatchVpsResponseStatusStage.Stopped,
                _ => null,
            };
        }
    }
}