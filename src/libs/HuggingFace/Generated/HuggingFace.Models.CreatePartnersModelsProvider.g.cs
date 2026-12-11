
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreatePartnersModelsProvider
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
    public static class CreatePartnersModelsProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreatePartnersModelsProvider value)
        {
            return value switch
            {
                CreatePartnersModelsProvider.Deepinfra => "deepinfra",
                CreatePartnersModelsProvider.FalAi => "fal-ai",
                CreatePartnersModelsProvider.HfInference => "hf-inference",
                CreatePartnersModelsProvider.Openrouter => "openrouter",
                CreatePartnersModelsProvider.Replicate => "replicate",
                CreatePartnersModelsProvider.Wavespeed => "wavespeed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreatePartnersModelsProvider? ToEnum(string value)
        {
            return value switch
            {
                "deepinfra" => CreatePartnersModelsProvider.Deepinfra,
                "fal-ai" => CreatePartnersModelsProvider.FalAi,
                "hf-inference" => CreatePartnersModelsProvider.HfInference,
                "openrouter" => CreatePartnersModelsProvider.Openrouter,
                "replicate" => CreatePartnersModelsProvider.Replicate,
                "wavespeed" => CreatePartnersModelsProvider.Wavespeed,
                _ => null,
            };
        }
    }
}