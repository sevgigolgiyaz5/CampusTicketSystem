using CampusTicketSystem.DTOs;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CampusTicketSystem.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<NotificationService> _logger;
        private readonly HttpClient _httpClient;

        public NotificationService(
            IConfiguration configuration,
            ILogger<NotificationService> logger,
            HttpClient httpClient)
        {
            _configuration = configuration;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<bool> SendTicketResolvedNotificationAsync(TicketDto ticket)
        {
            try
            {
                _logger.LogInformation("Notification Service: Sending resolved notification for ticket {TicketId}", ticket.Id);

                // Try email first
                var emailSent = await SendEmailNotificationAsync(ticket);
                if (emailSent)
                {
                    _logger.LogInformation("Notification Service: Email notification sent successfully for ticket {TicketId}", ticket.Id);
                    return true;
                }

                // Try Slack webhook if email fails
                var slackSent = await SendSlackNotificationAsync(ticket);
                if (slackSent)
                {
                    _logger.LogInformation("Notification Service: Slack notification sent successfully for ticket {TicketId}", ticket.Id);
                    return true;
                }

                _logger.LogWarning("Notification Service: Failed to send notification for ticket {TicketId}", ticket.Id);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Notification Service: Error sending notification for ticket {TicketId}", ticket.Id);
                return false;
            }
        }

        private async Task<bool> SendEmailNotificationAsync(TicketDto ticket)
        {
            try
            {
                var smtpHost = _configuration["Email:SmtpHost"];
                var smtpPort = _configuration.GetValue<int>("Email:SmtpPort", 587);
                var smtpUser = _configuration["Email:SmtpUser"];
                var smtpPassword = _configuration["Email:SmtpPassword"];
                var fromEmail = _configuration["Email:FromEmail"] ?? smtpUser;
                var toEmail = ticket.CreatedByUserName; // In real app, get user email from user service

                if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUser) || string.IsNullOrEmpty(smtpPassword))
                {
                    _logger.LogWarning("Email configuration not set, skipping email notification");
                    return false;
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Kampüs Destek Sistemi", fromEmail));
                message.To.Add(new MailboxAddress(ticket.CreatedByUserName, toEmail ?? "user@university.edu"));
                message.Subject = $"Ticket #{ticket.Id} Çözüldü: {ticket.Title}";

                // Kısa açıklama (PDF gereksinimi: "Kısa açıklama")
                var shortDescription = ticket.Description.Length > 200 
                    ? ticket.Description.Substring(0, 200) + "..." 
                    : ticket.Description;

                var body = $@"
Merhaba {ticket.CreatedByUserName},

Ticket'ınız çözüldü:

Ticket ID: #{ticket.Id}
Başlık: {ticket.Title}
Son Durum: {ticket.Status}
Çözülme Tarihi: {ticket.ResolvedAt?.ToString("dd.MM.yyyy HH:mm") ?? DateTime.Now.ToString("dd.MM.yyyy HH:mm")}

Kısa Açıklama: {shortDescription}

Detaylar için sisteme giriş yapabilirsiniz.

Saygılarımızla,
Kampüs Destek Ekibi
";

                message.Body = new TextPart("plain")
                {
                    Text = body
                };

                using var client = new SmtpClient();
                await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(smtpUser, smtpPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                _logger.LogInformation("Email notification sent successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email notification");
                return false;
            }
        }

        private async Task<bool> SendSlackNotificationAsync(TicketDto ticket)
        {
            try
            {
                var webhookUrl = _configuration["Slack:WebhookUrl"];
                if (string.IsNullOrEmpty(webhookUrl))
                {
                    _logger.LogWarning("Slack webhook URL not configured, skipping Slack notification");
                    return false;
                }

                var shortDesc = ticket.Description.Length > 200 
                    ? ticket.Description.Substring(0, 200) + "..." 
                    : ticket.Description;
                var resolvedDate = ticket.ResolvedAt?.ToString("dd.MM.yyyy HH:mm") ?? DateTime.Now.ToString("dd.MM.yyyy HH:mm");

                var payload = new
                {
                    text = $"🎉 Ticket Çözüldü!",
                    blocks = new object[]
                    {
                        new
                        {
                            type = "header",
                            text = new { type = "plain_text", text = $"Ticket #{ticket.Id} Çözüldü" }
                        },
                        new
                        {
                            type = "section",
                            fields = new object[]
                            {
                                new { type = "mrkdwn", text = $"*Ticket ID:*\n#{ticket.Id}" },
                                new { type = "mrkdwn", text = $"*Başlık:*\n{ticket.Title}" },
                                new { type = "mrkdwn", text = $"*Son Durum:*\n{ticket.Status}" },
                                new { type = "mrkdwn", text = $"*Çözülme Tarihi:*\n{resolvedDate}" }
                            }
                        },
                        new
                        {
                            type = "section",
                            text = new { type = "mrkdwn", text = $"*Kısa Açıklama:*\n{shortDesc}" }
                        }
                    }
                };

                var json = System.Text.Json.JsonSerializer.Serialize(payload);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(webhookUrl, content);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Slack notification sent successfully");
                    return true;
                }
                else
                {
                    _logger.LogWarning("Slack webhook returned status code: {StatusCode}", response.StatusCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send Slack notification");
                return false;
            }
        }
    }
}

