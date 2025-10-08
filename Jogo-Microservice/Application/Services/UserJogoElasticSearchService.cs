using Application.DTOs;
using Application.Exceptions;
using Application.Helper;
using AutoMapper;
using Domain.Entity;
using Nest;

namespace Application.Services
{
    public class UserJogoElasticSearchService
    {
        private readonly ElasticClient _client;
        private readonly IMapper _mapper;
        private readonly BaseLogger<UserJogoElasticSearchService> _logger;
        private const string IndexName = "userjogo";

        public UserJogoElasticSearchService(ElasticClient client, IMapper mapper, BaseLogger<UserJogoElasticSearchService> logger)
        {
            _client = client;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task AddUserJogo(string email, Jogo jogo)
        {
            try
            {
                _logger.LogInformation($"[Elastic] Indexando novo userJogo: {email}");

                var userJogoIndex = _mapper.Map<UserJogoIndex>(new UserJogo() { Email = email, Jogo = jogo });

                var response = await _client.IndexAsync(userJogoIndex, idx => idx.Index(IndexName));

                if (!response.IsValid)
                {
                    _logger.LogError($"[Elastic] Falha ao indexar userJogo {email}. Erro: {response.ServerError?.Error.Reason}");
                    throw new ElasticSearchException("Erro ao indexar user jogo no Elasticsearch.");
                }

                _logger.LogInformation($"[Elastic] User jogo '{email}' indexado com sucesso no Elasticsearch (Id: {userJogoIndex.Id}).");
            }
            catch (Exception ex)
            {
                _logger.LogError($"[Elastic] Exceção ao indexar user jogo {email}. Ex: {ex.Message}");
                throw;
            }
        }


        public async Task<List<TopJogoDTO>> GetTop10JogosAsync()
        {
            try
            {
                _logger.LogInformation("[Elastic] Buscando top 10 jogos mais populares...");

                var response = await _client.SearchAsync<UserJogoIndex>(s => s
                    .Index(IndexName)
                    .Size(0) // apenas agregação
                    .Aggregations(a => a
                        .Terms("top_jogos", t => t
                            .Field(f => f.Nome.Suffix("keyword"))
                            .Size(10)
                            .Order(o => o.Descending("_count"))
                        )
                    )
                );

                if (!response.IsValid)
                {
                    _logger.LogError($"[Elastic] Falha ao executar agregação. Erro: {response.ServerError?.Error.Reason}");
                    throw new ElasticSearchException("Erro ao buscar top jogos no Elasticsearch.");
                }

                var buckets = response.Aggregations.Terms("top_jogos").Buckets;

                var result = buckets
                    .Select(b => new TopJogoDTO
                    {
                        Name = b.Key as string ?? string.Empty,
                        Count = b.DocCount ?? 0
                    })
                    .ToList();

                _logger.LogInformation($"[Elastic] Top {result.Count} jogos mais populares retornados com sucesso.");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"[Elastic] Exceção ao buscar top jogos. Ex: {ex.Message}");
                throw;
            }
        }

    }
}
