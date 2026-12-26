
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetVpsResponseStatusStage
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
    public static class GetVpsResponseStatusStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetVpsResponseStatusStage value)
        {
            return value switch
            {
                GetVpsResponseStatusStage.Error => "ERROR",
                GetVpsResponseStatusStage.Pending => "PENDING",
                GetVpsResponseStatusStage.Running => "RUNNING",
                GetVpsResponseStatusStage.Stopped => "STOPPED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetVpsResponseStatusStage? ToEnum(string value)
        {
            return value switch
            {
                "ERROR" => GetVpsResponseStatusStage.Error,
                "PENDING" => GetVpsResponseStatusStage.Pending,
                "RUNNING" => GetVpsResponseStatusStage.Running,
                "STOPPED" => GetVpsResponseStatusStage.Stopped,
                _ => null,
            };
        }
    }
}