
#nullable enable

namespace HuggingFace
{
    /// <summary>
    /// Whether a job submitted now would get this hardware soon. Absent when unknown.
    /// </summary>
    public enum GetJobsHardwareResponseItemAvailability
    {
        /// <summary>
        ///
        /// </summary>
        Available,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        NotAvailable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetJobsHardwareResponseItemAvailabilityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetJobsHardwareResponseItemAvailability value)
        {
            return value switch
            {
                GetJobsHardwareResponseItemAvailability.Available => "available",
                GetJobsHardwareResponseItemAvailability.Low => "low",
                GetJobsHardwareResponseItemAvailability.NotAvailable => "not_available",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetJobsHardwareResponseItemAvailability? ToEnum(string value)
        {
            return value switch
            {
                "available" => GetJobsHardwareResponseItemAvailability.Available,
                "low" => GetJobsHardwareResponseItemAvailability.Low,
                "not_available" => GetJobsHardwareResponseItemAvailability.NotAvailable,
                _ => null,
            };
        }
    }
}