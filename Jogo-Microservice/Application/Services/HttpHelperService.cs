using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Application.Helper;
using Application.Configurations;
using Domain.Entity;

namespace Application.Services
{
    public class EmailRequest
    {
        public string To { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }

    public class HttpHelperService
    {
        private HttpConfig _httpConfiguration;
        private BaseLogger<HttpHelperService> _logger;

        private const string pagamentoEndpoint = "https://fiapcloudgameslower.azure-api.net/pagamento/compra";
        private const string emailEndpoint = "https://fiapcloudgameslower.azure-api.net/notification/SendEmail";

        public HttpHelperService(HttpConfig httpConfiguration, BaseLogger<HttpHelperService> logger)
        {
            _httpConfiguration = httpConfiguration;
            _logger = logger;
        }
        public async Task<HttpResponseMessage> EnviarJogoAsync(Jogo jogoDTO, string jwtToken)
        {
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
            httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _httpConfiguration.ApimKey);

            var jogoPayload = new
            {
                jogoId = jogoDTO.Id,
                preco = jogoDTO.Preco
            };
            var jsonContent = JsonSerializer.Serialize(jogoPayload);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(pagamentoEndpoint, content);
            return response;
        }

        public async Task SendEmail(string to, string subject, string body)
        {
            var email = new EmailRequest
            {
                To = to,
                Subject = subject,
                Body = body
            };

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _httpConfiguration.ApimKey);
            httpClient.DefaultRequestHeaders.Add("x-functions-key", _httpConfiguration.FunctionKey);

            var json = System.Text.Json.JsonSerializer.Serialize(email);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _logger.LogInformation("Enviando Email para: " + to);
            try
            {
                var response = await httpClient.PostAsync(emailEndpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation(responseContent);
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro ao enviar email: " + ex.Message);
            }
        }
    }
}
