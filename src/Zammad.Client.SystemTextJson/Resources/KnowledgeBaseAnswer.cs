using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Zammad.Client.Resources;

public class KnowledgeBaseAnswer
{
    [JsonPropertyName("id")]
    public KnowledgeBaseAnswerId Id { get; set; }

    [JsonPropertyName("category_id")]
    public KnowledgeBaseCategoryId? CategoryId { get; set; }

    [JsonPropertyName("position")]
    public int? Position { get; set; }

    [JsonPropertyName("archived_at")]
    public DateTimeOffset? ArchivedAt { get; set; }

    [JsonPropertyName("internal_at")]
    public DateTimeOffset? InternalAt { get; set; }

    [JsonPropertyName("published_at")]
    public DateTimeOffset? PublishedAt { get; set; }

    [JsonPropertyName("promoted")]
    public bool? Promoted { get; set; }

    [JsonPropertyName("internal_note")]
    public string? InternalNote { get; set; }

    [JsonPropertyName("archived_by_id")]
    public UserId? ArchivedById { get; set; }

    [JsonPropertyName("internal_by_id")]
    public UserId? InternalById { get; set; }

    [JsonPropertyName("published_by_id")]
    public UserId? PublishedById { get; set; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("translation_ids")]
    public List<KnowledgeBaseAnswerTranslationId>? TranslationIds { get; set; }

    [JsonPropertyName("attachments")]
    public List<KnowledgeBaseAttachment>? Attachments { get; set; }

    [JsonPropertyName("tags")]
    public List<string>? Tags { get; set; }
}

public class KnowledgeBaseAnswerTranslation
{
    [JsonPropertyName("id")]
    public KnowledgeBaseAnswerTranslationId Id { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("kb_locale_id")]
    public KnowledgeBaseLocaleId? KbLocaleId { get; set; }

    [JsonPropertyName("answer_id")]
    public KnowledgeBaseAnswerId? AnswerId { get; set; }

    [JsonPropertyName("content_id")]
    public KnowledgeBaseAnswerTranslationContentId? ContentId { get; set; }

    [JsonPropertyName("created_by_id")]
    public UserId? CreatedById { get; set; }

    [JsonPropertyName("updated_by_id")]
    public UserId? UpdatedById { get; set; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }
}

public class KnowledgeBaseAnswerTranslationContent
{
    [JsonPropertyName("id")]
    public KnowledgeBaseAnswerTranslationContentId Id { get; set; }

    [JsonPropertyName("body")]
    public string? Body { get; set; }

    [JsonPropertyName("attachments")]
    public List<KnowledgeBaseAttachment>? Attachments { get; set; }
}

public class KnowledgeBaseAttachment
{
    [JsonPropertyName("id")]
    public AttachmentId Id { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("preview_url")]
    public string? PreviewUrl { get; set; }

    [JsonPropertyName("filename")]
    public string? Filename { get; set; }

    [JsonPropertyName("size")]
    public string? Size { get; set; }

    [JsonPropertyName("preferences")]
    public IDictionary<string, object>? Preferences { get; set; }
}
