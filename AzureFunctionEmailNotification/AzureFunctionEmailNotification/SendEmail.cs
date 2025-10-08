using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;
using Newtonsoft.Json;

namespace AzureFunctionEmailNotification;

public class SendEmail
{
    private readonly ILogger<SendEmail> _logger;

    public SendEmail(ILogger<SendEmail> logger)
    {
        _logger = logger;
    }

    public class EmailRequest
    {
        public string To { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }

    [Function("SendEmail")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        _logger.LogInformation("SendEmail function triggered.");

        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var emailRequest = JsonConvert.DeserializeObject<EmailRequest>(requestBody);

        if (emailRequest == null || string.IsNullOrEmpty(emailRequest.To))
        {
            return new BadRequestObjectResult("Invalid request. Must include 'to', 'subject', and 'body'.");
        }

        try
        {
            var apiKey = Environment.GetEnvironmentVariable("SENDGRID_API_KEY");
            var client = new SendGridClient(apiKey);

            var from = new EmailAddress("losano444@hotmail.com", "FIAP Cloud Games");
            var subject = emailRequest.Subject;
            var to = new EmailAddress(emailRequest.To);
            var plainTextContent = emailRequest.Body;
            var htmlContent = $"<p>{emailRequest.Body}</p>";

            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);

            var response = await client.SendEmailAsync(msg);

            if (response.IsSuccessStatusCode)
            {
                return new OkObjectResult($"Email enviado para {emailRequest.To}");
            }
            else
            {
                var body = await response.Body.ReadAsStringAsync();
                _logger.LogError($"SendGrid error: {body}");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar email");
            return new StatusCodeResult(StatusCodes.Status500InternalServerError);
        }
    }
}
