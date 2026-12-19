
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetVpsResponseItemStatusStage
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
    public static class GetVpsResponseItemStatusStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetVpsResponseItemStatusStage value)
        {
            return value switch
            {
                GetVpsResponseItemStatusStage.Error => "ERROR",
                GetVpsResponseItemStatusStage.Pending => "PENDING",
                GetVpsResponseItemStatusStage.Running => "RUNNING",
                GetVpsResponseItemStatusStage.Stopped => "STOPPED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetVpsResponseItemStatusStage? ToEnum(string value)
        {
            return value switch
            {
                "ERROR" => GetVpsResponseItemStatusStage.Error,
                "PENDING" => GetVpsResponseItemStatusStage.Pending,
                "RUNNING" => GetVpsResponseItemStatusStage.Running,
                "STOPPED" => GetVpsResponseItemStatusStage.Stopped,
                _ => null,
            };
        }
    }
}