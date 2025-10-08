using Application.Configurations;
using Application.Helper;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Application.Services
{
    public class EmailRequest
    {
        public string To { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }

    public class EmailService
    {
        private HTTPConfig _httpConfiguration;
        private BaseLogger<UserService> _logger;

        private const string URL = "https://fiapcloudgameslower.azure-api.net/notification/SendEmail";
        public EmailService(HTTPConfig httpConfiguration, BaseLogger<UserService> logger)
        {
            _httpConfiguration = httpConfiguration;
            _logger = logger;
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
                var response = await httpClient.PostAsync(URL, content);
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
