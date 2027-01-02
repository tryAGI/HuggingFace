#nullable enable

namespace HuggingFace.JsonConverters
{
    /// <inheritdoc />
    public sealed class GetSpacesTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevelNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::HuggingFace.GetSpacesTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel?>
    {
        /// <inheritdoc />
        public override global::HuggingFace.GetSpacesTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::HuggingFace.GetSpacesTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevelExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::HuggingFace.GetSpacesTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::HuggingFace.GetSpacesTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::HuggingFace.GetSpacesTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevel? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::HuggingFace.GetSpacesTreeResponseItemSecurityFileStatusProtectAiScanChatTemplateFindingLevelExtensions.ToValueString(value.Value));
            }
        }
    }
}
