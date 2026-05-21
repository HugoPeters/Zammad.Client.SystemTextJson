using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zammad.Client.Resources;

public class KnowledgeBaseTranslation
{
    [JsonPropertyName("id")]
    public KnowledgeBaseTranslationId Id { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("footer_note")]
    public string? FooterNote { get; set; }

    [JsonPropertyName("kb_locale_id")]
    public KnowledgeBaseLocaleId? KbLocaleId { get; set; }

    [JsonPropertyName("knowledge_base_id")]
    public KnowledgeBaseId? KnowledgeBaseId { get; set; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}