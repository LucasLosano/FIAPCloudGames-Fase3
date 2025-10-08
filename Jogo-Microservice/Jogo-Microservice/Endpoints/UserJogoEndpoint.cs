using Application.DTOs;
using Application.Services;
using Azure.Core;
using Domain.Entity;
using Elasticsearch.Net;
using Nest;

namespace Jogo_Microservice.Endpoints
{
    public static class UserJogoEndpoint
    {
        public static void MapUserJogoEndpoint(this WebApplication app)
        {
            var jogoMapGroup = app.MapGroup("/userjogos").RequireAuthorization();

            jogoMapGroup.MapGet("/", GetUserJogo);
            jogoMapGroup.MapGet("/recomendados", GetJogosRecomendados);
            jogoMapGroup.MapGet("/top", GetTopJogos);
            jogoMapGroup.MapPost("/", AddUserJogo);
            jogoMapGroup.MapPost("/compraJogo", IniciaCompra);
        }

        public static async Task<IResult> AddUserJogo(string jogoId, UserJogoService userJogoService, UserJogoElasticSearchService userJogoElasticSearchService, JogoService jogoService, HttpContext httpContext, HttpHelperService httpService)
        {
            var email = httpContext.User.Claims.FirstOrDefault(c => c.Type.Contains("nameidentifier"))?.Value;
            var jogo = await jogoService.GetJogoById(jogoId);
            await userJogoService.AddUserJogo(email!, jogo);
            await userJogoElasticSearchService.AddUserJogo(email!, jogo);
            await httpService.SendEmail(email, "Compra concluída!", $"Parabéns por adquirir {jogo.Nome}.");
            return TypedResults.Created();
        }

        public static async Task<IResult> IniciaCompra(string jogoId, JogoService jogoService, UserJogoService userJogoService, HttpRequest request, HttpHelperService httpService)
        {
            var jogo = await jogoService.GetJogoById(jogoId);

            var jwtToken = request.Headers["Authorization"].ToString()?.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);
            var result = await httpService.EnviarJogoAsync(jogo, jwtToken);

            return TypedResults.Created(result.Content.ToString());
        }

        public static async Task<IResult> GetUserJogo(UserJogoService userJogoService, HttpContext httpContext)
        {
            var userJogos = await userJogoService.GetAllJogosByEmail(httpContext.User.Claims.FirstOrDefault(c => c.Type.Contains("nameidentifier"))?.Value);
            return TypedResults.Ok(userJogos);
        }

        public static async Task<IResult> GetJogosRecomendados(UserJogoService userJogoService, JogoElasticSearchService jogoElasticSearchService, HttpContext httpContext)
        {
            string userEmail = httpContext.User.Claims.FirstOrDefault(c => c.Type.Contains("nameidentifier"))?.Value;
            var userJogos = await userJogoService.GetAllJogosByEmail(userEmail);
            List<JogoDTO> jogos = await jogoElasticSearchService.GetJogosRecomendados(userJogos);
            return TypedResults.Ok(jogos);
        }

        public static async Task<IResult> GetTopJogos(UserJogoElasticSearchService userJogoElasticSearchService)
        {
            List<TopJogoDTO> jogos = await userJogoElasticSearchService.GetTop10JogosAsync();
            return TypedResults.Ok(jogos);
        }
    }
}
