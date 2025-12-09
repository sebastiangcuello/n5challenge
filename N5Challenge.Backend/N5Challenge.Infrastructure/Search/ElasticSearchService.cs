using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using N5Challenge.Domain.Entities;
using N5Challenge.Domain.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace N5Challenge.Infrastructure.Search
{
    public class ElasticSearchService : IElasticSearchService
    {
        private readonly ElasticsearchClient _client;
        private readonly ILogger<ElasticSearchService> _logger;
        private const string IndexName = "permissions";

        public ElasticSearchService(IConfiguration configuration, ILogger<ElasticSearchService> logger)
        {
            _logger = logger;
            var url = configuration["Elasticsearch:Url"];
            var settings = new ElasticsearchClientSettings(new Uri(url))
                .DefaultIndex(IndexName);
            
            _client = new ElasticsearchClient(settings);
        }

        public async Task IndexPermissionAsync(Permission permission, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.IndexAsync(permission, idx => idx.Index(IndexName), cancellationToken);
                if (!response.IsValidResponse)
                {
                    _logger.LogError($"Failed to index permission ID {permission.Id} to Elasticsearch. Debug Information: {response.DebugInformation}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while indexing permission ID {PermissionId} to Elasticsearch", permission.Id);
            }
        }
    }
}
