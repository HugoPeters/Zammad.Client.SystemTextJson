using System.Threading.Tasks;

using Zammad.Client.Core;
using Zammad.Client.Resources;

namespace Zammad.Client;

public interface IKnowledgeBaseAnswersService
{
    Task<KnowledgeBaseOverview?> GetKnowledgeBaseOverviewAsync();

    Task<KnowledgeBase?> GetKnowledgeBaseAsync(KnowledgeBaseId id);

    Task<KnowledgeBaseCategory?> GetKnowledgeBaseCategoryAsync(
        KnowledgeBaseId knowledgeBaseId,
        KnowledgeBaseCategoryId categoryId
    );

    Task<KnowledgeBaseAnswerResponse?> GetKnowledgeBaseAnswerAsync(
        KnowledgeBaseId knowledgeBaseId,
        KnowledgeBaseAnswerId answerId,
        KnowledgeBaseAnswerTranslationId? includeContents = null
    );
}

public sealed partial class ZammadClient : IKnowledgeBaseAnswersService
{
    private const string KnowledgeBasesEndpoint = "/api/v1/knowledge_bases";

    public async Task<KnowledgeBaseOverview?> GetKnowledgeBaseOverviewAsync()
        => await PostAsync<KnowledgeBaseOverview>($"{KnowledgeBasesEndpoint}/init");

    public async Task<KnowledgeBase?> GetKnowledgeBaseAsync(KnowledgeBaseId id)
        => await GetAsync<KnowledgeBase>($"{KnowledgeBasesEndpoint}/{id}");

    public Task<KnowledgeBaseCategory?> GetKnowledgeBaseCategoryAsync(
        KnowledgeBaseId knowledgeBaseId,
        KnowledgeBaseCategoryId categoryId
    ) => GetAsync<KnowledgeBaseCategory>(
        $"/api/v1/knowledge_bases/{knowledgeBaseId}/categories/{categoryId}"
        );

    public async Task<KnowledgeBaseAnswerResponse?> GetKnowledgeBaseAnswerAsync(
        KnowledgeBaseId knowledgeBaseId,
        KnowledgeBaseAnswerId answerId,
        KnowledgeBaseAnswerTranslationId? includeContents = null
    )
    {
        var builder = new QueryBuilder();

        if (includeContents is not null)
        {
            builder.Add("include_contents", includeContents.Value.ToString());
        }

        return await GetAsync<KnowledgeBaseAnswerResponse>(
            $"{KnowledgeBasesEndpoint}/{knowledgeBaseId}/answers/{answerId}",
            builder.ToString()
        );
    }
}
