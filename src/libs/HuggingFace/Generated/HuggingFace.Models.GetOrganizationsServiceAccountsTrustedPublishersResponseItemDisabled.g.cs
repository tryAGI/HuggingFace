
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabled
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabledReasonJsonConverter))]
        public global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabledReason Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabled" /> class.
        /// </summary>
        /// <param name="reason"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabled(
            global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabledReason reason)
        {
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabled" /> class.
        /// </summary>
        public GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabled()
        {
        }

    }
}