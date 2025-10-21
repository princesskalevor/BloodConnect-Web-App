using System.Net;
using System.Net.Mail;

namespace BloodConnect.Services
{
    
        public class EmailService : IEmailService
        {
            private readonly IConfiguration _configuration;

            public EmailService(IConfiguration configuration)
            {
                _configuration = configuration;
            }

            public async Task SendEmailAsync(string toEmail, string subject, string body)
            {
                try
                {
                    var smtpServer = _configuration["EmailSettings:SmtpServer"];
                    var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
                    var smtpUsername = _configuration["EmailSettings:SmtpUsername"];
                    var smtpPassword = _configuration["EmailSettings:SmtpPassword"];
                    var fromEmail = _configuration["EmailSettings:FromEmail"];

                    using (var client = new SmtpClient(smtpServer, smtpPort))
                    {
                        client.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
                        client.EnableSsl = true;

                        var mailMessage = new MailMessage
                        {
                            From = new MailAddress(fromEmail, "BloodConnect System"),
                            Subject = subject,
                            Body = body,
                            IsBodyHtml = true
                        };

                        mailMessage.To.Add(toEmail);

                        await client.SendMailAsync(mailMessage);
                    }
                }
                catch (Exception ex)
                {
                    // Log error (you can implement logging here)
                    throw new Exception($"Failed to send email: {ex.Message}");
                }
            }

            public async Task SendDonationConfirmationAsync(string toEmail, string donorName, string bloodType, decimal quantity)
            {
                var subject = "Thank You for Your Blood Donation!";
                var body = $@"
                <html>
                <body>
                    <h2>Dear {donorName},</h2>
                    <p>Thank you for your generous blood donation!</p>
                    <p><strong>Donation Details:</strong></p>
                    <ul>
                        <li>Blood Type: {bloodType}</li>
                        <li>Quantity: {quantity} units</li>
                        <li>Date: {DateTime.Now:MMMM dd, yyyy}</li>
                    </ul>
                    <p>Your donation will help save lives!</p>
                    <p>Best regards,<br/>BloodConnect Team</p>
                </body>
                </html>
            ";

                await SendEmailAsync(toEmail, subject, body);
            }

            public async Task SendRecipientNotificationAsync(string toEmail, string recipientName, string bloodType)
            {
                var subject = "Blood Request Received";
                var body = $@"
                <html>
                <body>
                    <h2>Dear {recipientName},</h2>
                    <p>We have received your blood request.</p>
                    <p><strong>Request Details:</strong></p>
                    <ul>
                        <li>Blood Type: {bloodType}</li>
                        <li>Request Date: {DateTime.Now:MMMM dd, yyyy}</li>
                    </ul>
                    <p>We will notify you once a match is found.</p>
                    <p>Best regards,<br/>BloodConnect Team</p>
                </body>
                </html>
            ";

                await SendEmailAsync(toEmail, subject, body);
            }
        }
    }

