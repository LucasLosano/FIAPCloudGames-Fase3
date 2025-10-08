using Application.DTOs;
using Application.Services;
using Domain.Entity;
using Elasticsearch.Net;
using Nest;

namespace Jogo_Microservice.Endpoints
{
    public static class JogoEndpoint
    {
        public static void MapJogoEndpoint(this WebApplication app)
        {
            var jogoMapGroup = app.MapGroup("/").RequireAuthorization();


            jogoMapGroup.MapGet("/", GetAllJogos);
            jogoMapGroup.MapPost("/", CreateJogo).RequireAuthorization("Administrador");
            jogoMapGroup.MapDelete("/id", DeleteJogo).RequireAuthorization("Administrador");
            jogoMapGroup.MapPut("/id", UpdateJogo).RequireAuthorization("Administrador");
        }

        public static async Task<IResult> CreateJogo(JogoDTO jogoDTO, JogoService jogoService, JogoElasticSearchService jogoElasticSearchService)
        {
            await jogoService.AddJogo(jogoDTO);
            await jogoElasticSearchService.AddJogo(jogoDTO);
            return TypedResults.Created();
        }

        public static async Task<IResult> GetAllJogos(JogoService jogoService, ElasticClient client)
        {            
            List<JogoDTO> jogos = await jogoService.GetAllJogos();
            return TypedResults.Ok(jogos);
        }

        public static async Task<IResult> DeleteJogo(string id, JogoService jogoService, JogoElasticSearchService jogoElasticSearchService)
        {
            await jogoService.DeleteJogoById(id);
            await jogoElasticSearchService.DeleteJogoById(id);
            return TypedResults.NoContent();
        }

        public static async Task<IResult> UpdateJogo(string id, JogoDTO jogoDTO, JogoService jogoService, JogoElasticSearchService jogoElasticSearchService)
        {
            await jogoService.UpdateJogoById(id, jogoDTO);
            await jogoElasticSearchService.UpdateJogoById(id, jogoDTO);
            return TypedResults.NoContent();
        }        
    }
}
