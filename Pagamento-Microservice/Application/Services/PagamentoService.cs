using Application.DTOs;
using Application.Exceptions;
using Application.Helper;
using AutoMapper;
using Domain.Entity;
using Domain.Repository;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;
namespace Application.Services
{
    public class PagamentoService
    {
        IPaymentEventRepository _pagamentoRepository;
        IMapper _mapper;
        BaseLogger<PagamentoService> _logger;
        public PagamentoService(IPaymentEventRepository pagamentoRepository, IMapper mapper, BaseLogger<PagamentoService> logger)
        {
            _pagamentoRepository = pagamentoRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<object> CreatePurchaseAsync(PagamentoDTO pagamentoDTO)
        {
            _logger.LogInformation("Criando novo pagamento (Purchase).");

            ValidatePagamento(pagamentoDTO);

            var eventData = new PaymentRequested
            {
                PaymentId = Guid.NewGuid().ToString(),
                JogoId = pagamentoDTO.JogoId,
                Preco = pagamentoDTO.Preco
            };

            var paymentEvent = new PaymentEvent
            {
                Id = Guid.NewGuid().ToString(),
                PaymentId = eventData.PaymentId,
                EventType = nameof(PaymentRequested),
                Data = JsonSerializer.Serialize(eventData)
            };

            await _pagamentoRepository.Add(paymentEvent);

            _logger.LogInformation($"Pagamento criado com PaymentId: {paymentEvent.Id}");
            return new { PaymentId = paymentEvent.PaymentId, Status = "Requested" };
        }

        public async Task<object> AuthorizePaymentAsync(string paymentId, string authorizedBy)
        {
            _logger.LogInformation($"Autorizando pagamento {paymentId} por {authorizedBy}");

            var lastEvent = await _pagamentoRepository.GetLastEventByPaymentId(paymentId);

            if (lastEvent == null)
                throw new NotFoundException($"Não existe pagamento com Id: {paymentId}");

            if (lastEvent.EventType == nameof(PaymentAuthorized))
                throw new BadDataException($"Pagamento já foi autorizado: {paymentId}");

            var eventData = JsonSerializer.Deserialize<PaymentAuthorized>(lastEvent.Data);
            eventData.AuthorizedBy = authorizedBy;

            var paymentEvent = new PaymentEvent
            {
                Id = Guid.NewGuid().ToString(),
                PaymentId = eventData.PaymentId,
                EventType = nameof(PaymentAuthorized),
                Data = JsonSerializer.Serialize(eventData)
            };

            await _pagamentoRepository.Add(paymentEvent);
            _logger.LogInformation($"Pagamento {paymentId} autorizado com sucesso.");
            return new { PaymentId = paymentId, JogoId = eventData.JogoId, Status = "Authorized" };
        }

        public async Task<object?> GetPaymentStateAsync(string paymentId)
        {
            _logger.LogInformation($"Consultando estado atual do pagamento {paymentId}");

            var @event = await _pagamentoRepository.GetLastEventByPaymentId(paymentId);
            if (@event == null)
                throw new NotFoundException($"Não existe pagamento com Id: {paymentId}");            

            _logger.LogInformation($"Estado atual do pagamento {paymentId}: {@event.EventType}");
            return new { PaymentId = paymentId, Status = @event.EventType };
        }
        

        public async Task<List<PaymentEvent>> GetPaymentHistoryAsync(string paymentId)
        {
            _logger.LogInformation($"Buscando histórico completo do pagamento {paymentId}");

            var events = await _pagamentoRepository.GetAllEventsByPaymentId(paymentId);
            if (events == null || !events.Any())
                throw new NotFoundException($"Não existe pagamento com Id: {paymentId}");

            _logger.LogInformation($"{events.Count} eventos encontrados para o pagamento {paymentId}");
            return events;
        }

        private void ValidatePagamento(PagamentoDTO pagamento)
        {
            string errorMessage = "";
            errorMessage = ValidationHelper.ValidaEmpties<PagamentoDTO>(pagamento, errorMessage);

            if (!string.IsNullOrEmpty(errorMessage))
                throw new BadDataException(errorMessage.Trim());
        }
    }
}
