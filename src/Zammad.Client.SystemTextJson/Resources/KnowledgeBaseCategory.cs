using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zammad.Client.Resources;

public class KnowledgeBaseCategory
{
    [JsonPropertyName("id")]
    public KnowledgeBaseCategoryId Id { get; set; }

    [JsonPropertyName("knowledge_base_id")]
    public KnowledgeBaseId? KnowledgeBaseId { get; set; }

    [JsonPropertyName("parent_id")]
    public KnowledgeBaseCategoryId? ParentId { get; set; }

    [JsonPropertyName("category_icon")]
    public string? CategoryIcon { get; set; }

    [JsonPropertyName("position")]
    public int? Position { get; set; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("translation_ids")]
    public List<KnowledgeBaseCategoryTranslationId>? TranslationIds { get; set; }

    [JsonPropertyName("answer_ids")]
    public List<KnowledgeBaseAnswerId>? AnswerIds { get; set; }

    [JsonPropertyName("child_ids")]
    public List<KnowledgeBaseCategoryId>? ChildIds { get; set; }

    [JsonPropertyName("permission_ids")]
    public List<int>? PermissionIds { get; set; }

    [JsonPropertyName("permissions_effective")]
    public List<JsonElement>? PermissionsEffective { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}