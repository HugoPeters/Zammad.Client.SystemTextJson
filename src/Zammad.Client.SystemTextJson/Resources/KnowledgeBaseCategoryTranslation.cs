using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zammad.Client.Resources;

public class KnowledgeBaseCategoryTranslation
{
    [JsonPropertyName("id")]
    public KnowledgeBaseCategoryTranslationId Id { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("kb_locale_id")]
    public KnowledgeBaseLocaleId? KbLocaleId { get; set; }

    [JsonPropertyName("category_id")]
    public KnowledgeBaseCategoryId? CategoryId { get; set; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}