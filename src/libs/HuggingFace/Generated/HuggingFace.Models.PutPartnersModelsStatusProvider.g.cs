
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum PutPartnersModelsStatusProvider
    {
        /// <summary>
        ///
        /// </summary>
        Deepinfra,
        /// <summary>
        ///
        /// </summary>
        FalAi,
        /// <summary>
        ///
        /// </summary>
        HfInference,
        /// <summary>
        ///
        /// </summary>
        Openrouter,
        /// <summary>
        ///
        /// </summary>
        Replicate,
        /// <summary>
        ///
        /// </summary>
        Wavespeed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutPartnersModelsStatusProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPartnersModelsStatusProvider value)
        {
            return value switch
            {
                PutPartnersModelsStatusProvider.Deepinfra => "deepinfra",
                PutPartnersModelsStatusProvider.FalAi => "fal-ai",
                PutPartnersModelsStatusProvider.HfInference => "hf-inference",
                PutPartnersModelsStatusProvider.Openrouter => "openrouter",
                PutPartnersModelsStatusProvider.Replicate => "replicate",
                PutPartnersModelsStatusProvider.Wavespeed => "wavespeed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPartnersModelsStatusProvider? ToEnum(string value)
        {
            return value switch
            {
                "deepinfra" => PutPartnersModelsStatusProvider.Deepinfra,
                "fal-ai" => PutPartnersModelsStatusProvider.FalAi,
                "hf-inference" => PutPartnersModelsStatusProvider.HfInference,
                "openrouter" => PutPartnersModelsStatusProvider.Openrouter,
                "replicate" => PutPartnersModelsStatusProvider.Replicate,
                "wavespeed" => PutPartnersModelsStatusProvider.Wavespeed,
                _ => null,
            };
        }
    }
}