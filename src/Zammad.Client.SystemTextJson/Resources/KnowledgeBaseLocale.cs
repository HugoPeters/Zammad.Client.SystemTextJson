using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zammad.Client.Resources;

public class KnowledgeBaseLocale
{
    [JsonPropertyName("id")]
    public KnowledgeBaseLocaleId Id { get; set; }

    [JsonPropertyName("knowledge_base_id")]
    public KnowledgeBaseId? KnowledgeBaseId { get; set; }

    [JsonPropertyName("system_locale_id")]
    public SystemLocaleId? SystemLocaleId { get; set; }

    [JsonPropertyName("primary")]
    public bool? Primary { get; set; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("knowledge_base_translation_ids")]
    public List<KnowledgeBaseTranslationId>? KnowledgeBaseTranslationIds { get; set; }

    [JsonPropertyName("category_translation_ids")]
    public List<KnowledgeBaseCategoryTranslationId>? CategoryTranslationIds { get; set; }

    [JsonPropertyName("answer_translation_ids")]
    public List<KnowledgeBaseAnswerTranslationId>? AnswerTranslationIds { get; set; }

    [JsonPropertyName("menu_item_ids")]
    public List<int>? MenuItemIds { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}