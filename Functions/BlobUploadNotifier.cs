using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Threading.Tasks;

namespace AzureFunctions_1.Functions
{
    public class BlobUploadNotifier
    {
        private readonly ILogger _logger;
        private readonly string _sendGridApiKey;
        private readonly string _notificationEmail;

        public BlobUploadNotifier(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<BlobUploadNotifier>();
            _sendGridApiKey = Environment.GetEnvironmentVariable("SendGridApiKey");
            _notificationEmail = Environment.GetEnvironmentVariable("NotificationEmail");
        }

        [Function("BlobUploadNotifier")]
        public async Task Run([BlobTrigger("uploads/{name}", Connection = "AzureWebJobsStorage")] byte[] myBlob, string name)
        {
            _logger.LogInformation($"Blob uploaded: {name}, Size: {myBlob.Length} bytes");

            var client = new SendGridClient(_sendGridApiKey);
            var from = new EmailAddress("no-reply@example.com", "Blob Notifier");
            var subject = "New File Uploaded to Blob Storage";
            var to = new EmailAddress(_notificationEmail);
            var plainTextContent = $"A new file '{name}' was uploaded to your blob storage.";
            var htmlContent = $"<strong>A new file '{name}' was uploaded to your blob storage.</strong>";
            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);

            var response = await client.SendEmailAsync(msg);
            _logger.LogInformation($"Email sent with status: {response.StatusCode}");
        }
    }
}