using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zammad.Client.Resources;

public class KnowledgeBase
{
    [JsonPropertyName("id")]
    public KnowledgeBaseId Id { get; set; }

    [JsonPropertyName("iconset")]
    public string? Iconset { get; set; }

    [JsonPropertyName("color_highlight")]
    public string? ColorHighlight { get; set; }

    [JsonPropertyName("color_header")]
    public string? ColorHeader { get; set; }

    [JsonPropertyName("color_header_link")]
    public string? ColorHeaderLink { get; set; }

    [JsonPropertyName("homepage_layout")]
    public string? HomepageLayout { get; set; }

    [JsonPropertyName("category_layout")]
    public string? CategoryLayout { get; set; }

    [JsonPropertyName("active")]
    public bool? Active { get; set; }

    [JsonPropertyName("show_feed_icon")]
    public bool? ShowFeedIcon { get; set; }

    [JsonPropertyName("custom_address")]
    public string? CustomAddress { get; set; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("translation_ids")]
    public List<KnowledgeBaseTranslationId>? TranslationIds { get; set; }

    [JsonPropertyName("kb_locale_ids")]
    public List<KnowledgeBaseLocaleId>? KbLocaleIds { get; set; }

    [JsonPropertyName("category_ids")]
    public List<KnowledgeBaseCategoryId>? CategoryIds { get; set; }

    [JsonPropertyName("answer_ids")]
    public List<KnowledgeBaseAnswerId>? AnswerIds { get; set; }

    [JsonPropertyName("permission_ids")]
    public List<int>? PermissionIds { get; set; }

    [JsonPropertyName("permissions_effective")]
    public List<JsonElement>? PermissionsEffective { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}