using Application.DTOs;
using Application.Services;
using Azure.Core;

namespace Pagamento_Microservice.Endpoints
{
    public static class PagamentoEndpoint
    {
        public static void MapPagamentoEndpoint(this WebApplication app)
        {
            var pagamentoMapGroup = app.MapGroup("/").RequireAuthorization();

            pagamentoMapGroup.MapPost("/compra", RealizarPedido);
            pagamentoMapGroup.MapPost("/autorizar/{id:guid}", ConcluirPedido);
            pagamentoMapGroup.MapGet("/{id:guid}", GetPaymentState);
            pagamentoMapGroup.MapGet("/{id:guid}/history", GetPaymentHistory);
        }

        public static async Task<IResult> RealizarPedido(
            PagamentoDTO pagamentoDTO,
            PagamentoService pagamentoService)
        {
            var result = await pagamentoService.CreatePurchaseAsync(pagamentoDTO);
            return TypedResults.Ok(result);
        }

        public static async Task<IResult> ConcluirPedido(
            string id,
            string authorizedBy,
            PagamentoService pagamentoService,
            HttpRequest request,
            HttpHelperService httpService)
        {
            var result = await pagamentoService.AuthorizePaymentAsync(id, authorizedBy);

            var jwtToken = request.Headers["Authorization"].ToString()?.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);
            await httpService.EnviarJogoAsync(result.GetType().GetProperty("JogoId")?.GetValue(result).ToString(), jwtToken);

            return TypedResults.Ok(result);
        }

        public static async Task<IResult> GetPaymentState(
            string id,
            PagamentoService pagamentoService)
        {
            var state = await pagamentoService.GetPaymentStateAsync(id);
            if (state == null)
                return TypedResults.NotFound();

            return TypedResults.Ok(state);
        }

        public static async Task<IResult> GetPaymentHistory(
            string id,
            PagamentoService pagamentoService)
        {
            var events = await pagamentoService.GetPaymentHistoryAsync(id);
            return TypedResults.Ok(events);
        }
    }
}
