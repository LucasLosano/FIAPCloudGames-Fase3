using Application.DTOs;
using Application.Exceptions;
using Application.Helper;
using AutoMapper;
using Domain.Entity;
using Nest;
namespace Application.Services
{
    public class JogoElasticSearchService
    {
        private readonly ElasticClient _client;
        IMapper _mapper;
        BaseLogger<JogoElasticSearchService> _logger;

        public JogoElasticSearchService(ElasticClient client, IMapper mapper, BaseLogger<JogoElasticSearchService> logger)
        {
            _client = client;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<JogoDTO>> GetJogosRecomendados(List<JogoDTO> userJogos)
        {
            try
            {
                _logger.LogInformation($"[Elastic] Gerando recomendações para os jogos do usuário: {string.Join(",", userJogos)}");

                var jogosId = userJogos.Select(jogo => jogo.Id).ToList();

                if (!jogosId.Any())
                {
                    _logger.LogWarning("[Elastic] Nenhum jogo do usuário encontrado no Elasticsearch.");
                    throw new NotFoundException("User não tem nenhum jogo para ser usado na recomendação.");
                }

                List<JogoIndex> recomendacoes = await GetRecomendations(jogosId);

                return _mapper.Map<List<JogoDTO>>(recomendacoes);
            }
            catch (Exception ex)
            {
                _logger.LogError($"[Elastic] Exceção ao buscar recomendações para os jogos.");
                throw;
            }
        }

        private async Task<List<JogoIndex>> GetRecomendations(List<string> jogosId)
        {
            List<JogoIndex> jogosToReturn = new List<JogoIndex>();
            foreach (var id in jogosId)
            {
                var response = await _client.SearchAsync<JogoIndex>(s =>
                                    s.Size(5)
                                    .Query(esQuery => esQuery
                                    .MoreLikeThis(mlt => mlt
                                            .Include(true)
                                            .Fields(f => f
                                                .Field(ff => ff.Nome)
                                                .Field(ff => ff.Genero)
                                                .Field(ff => ff.Empresa)
                                                .Field(ff => ff.Classificacao)
                                            ).Like(l => l.Document(d => d.Id(id)))
                                            .MinTermFrequency(1)
                                            .MinDocumentFrequency(1)
                                    ) && !esQuery
                                    .Ids(q => q.Values(jogosId)
                                    )
                                ));
                if (!response.IsValid)
                {
                    _logger.LogError($"[Elastic] Falha ao buscar recomendações. Erro: {response.ServerError?.Error.Reason}");
                    throw new ElasticSearchException("Erro ao buscar recomendações no Elasticsearch.");
                }
                jogosToReturn.AddRange(response.Documents.ToList());
            }
            return jogosToReturn.DistinctBy(jogo => jogo.Id).ToList();
        }

        public async Task AddJogo(JogoDTO jogoDTO)
        {
            try
            {
                _logger.LogInformation($"[Elastic] Indexando novo jogo: {jogoDTO.Nome}");

                var jogoIndex = _mapper.Map<JogoIndex>(jogoDTO);

                var response = await _client.IndexDocumentAsync(jogoIndex);

                if (!response.IsValid)
                {
                    _logger.LogError($"[Elastic] Falha ao indexar jogo {jogoDTO.Nome}. Erro: {response.ServerError?.Error.Reason}");
                    throw new ElasticSearchException("Erro ao indexar jogo no Elasticsearch.");
                }

                _logger.LogInformation($"[Elastic] Jogo '{jogoDTO.Nome}' indexado com sucesso no Elasticsearch (Id: {jogoIndex.Id}).");
            }
            catch (Exception ex)
            {
                _logger.LogError($"[Elastic] Exceção ao indexar jogo {jogoDTO.Nome}.");
                throw;
            }
        }

        public async Task UpdateJogoById(string id, JogoDTO jogoDTO)
        {
            try
            {
                _logger.LogInformation($"[Elastic] Atualizando jogo com id {id}.");

                var jogoIndex = _mapper.Map<JogoIndex>(jogoDTO);
                jogoIndex.Id = id.ToString();

                var response = await _client.UpdateAsync<JogoIndex>(id, u => u
                    .Doc(jogoIndex)
                    .DocAsUpsert(true) // cria se não existir
                );

                if (!response.IsValid)
                {
                    _logger.LogError($"[Elastic] Falha ao atualizar jogo {id}. Erro: {response.ServerError?.Error.Reason}");
                    throw new ElasticSearchException("Erro ao atualizar jogo no Elasticsearch.");
                }

                _logger.LogInformation($"[Elastic] Jogo com id {id} atualizado com sucesso no Elasticsearch.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"[Elastic] Exceção ao atualizar jogo com id {id}.");
                throw;
            }
        }

        public async Task DeleteJogoById(string id)
        {
            try
            {
                _logger.LogInformation($"[Elastic] Deletando jogo com id {id}.");

                var response = await _client.DeleteAsync<JogoIndex>(id);

                if (!response.IsValid)
                {
                    _logger.LogError($"[Elastic] Falha ao deletar jogo {id}. Erro: {response.ServerError?.Error.Reason}");
                    throw new ElasticSearchException("Erro ao deletar jogo no Elasticsearch.");
                }

                _logger.LogInformation($"[Elastic] Jogo com id {id} deletado com sucesso do Elasticsearch.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"[Elastic] Exceção ao deletar jogo com id {id}.");
                throw;
            }
        }
    }
}
