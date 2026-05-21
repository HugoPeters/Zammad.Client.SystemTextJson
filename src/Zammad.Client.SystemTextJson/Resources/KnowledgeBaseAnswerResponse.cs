using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zammad.Client.Resources;

public class KnowledgeBaseAnswerResponse
{
    [JsonPropertyName("id")]
    public KnowledgeBaseAnswerId Id { get; set; }

    [JsonPropertyName("assets")]
    public KnowledgeBaseOverview? Assets { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}
