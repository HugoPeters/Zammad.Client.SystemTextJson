using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zammad.Client.Resources;

public class KnowledgeBaseOverview
{
    [JsonPropertyName("KnowledgeBase")]
    public Dictionary<string, KnowledgeBase>? KnowledgeBases { get; set; }

    [JsonPropertyName("KnowledgeBaseTranslation")]
    public Dictionary<string, KnowledgeBaseTranslation>? KnowledgeBaseTranslations { get; set; }

    [JsonPropertyName("KnowledgeBaseLocale")]
    public Dictionary<string, KnowledgeBaseLocale>? KnowledgeBaseLocales { get; set; }

    [JsonPropertyName("KnowledgeBaseCategory")]
    public Dictionary<string, KnowledgeBaseCategory>? KnowledgeBaseCategories { get; set; }

    [JsonPropertyName("KnowledgeBaseCategoryTranslation")]
    public Dictionary<string, KnowledgeBaseCategoryTranslation>? KnowledgeBaseCategoryTranslations { get; set; }

    [JsonPropertyName("KnowledgeBaseAnswer")]
    public Dictionary<string, KnowledgeBaseAnswer>? KnowledgeBaseAnswers { get; set; }

    [JsonPropertyName("KnowledgeBaseAnswerTranslation")]
    public Dictionary<string, KnowledgeBaseAnswerTranslation>? KnowledgeBaseAnswerTranslations { get; set; }

    [JsonPropertyName("KnowledgeBaseAnswerTranslationContent")]
    public Dictionary<string, KnowledgeBaseAnswerTranslationContent>? KnowledgeBaseAnswerTranslationContents { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}