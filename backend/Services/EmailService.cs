using System.Text;
using MailKit.Net.Smtp;
using MimeKit;
using System.Threading.Tasks;

namespace club_backend.Services
{
    public class EmailService
    {
        private readonly string _smtpServer = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _smtpUsername = "mikugamecomputureclub@gmail.com";
        private readonly string _smtpPassword = "hjkn cxlk ithp ilvs";
        private readonly string _organizationName = "MikuGame computer club";


        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            MimeMessage message = new();
            message.From.Add(new MailboxAddress(_organizationName, _smtpUsername));
            message.To.Add(new MailboxAddress(toEmail, toEmail));

            message.Subject = subject;

            BodyBuilder bodyBuilder = new()
            {
                TextBody = body
            };

            message.Body = bodyBuilder.ToMessageBody();

            using (SmtpClient client = new())
            {
                try
                {
                    await client.ConnectAsync(_smtpServer, _smtpPort, false);
                    await client.AuthenticateAsync(_smtpUsername, _smtpPassword);

                    await client.SendAsync(message);

                    await client.DisconnectAsync(true);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending email: {ex.Message}");
                    throw;
                }
            }
        }


        public async Task SendVerificationEmailAsync(string toEmail, string verificationCode)
        {
            string verificationText =
                $"Hello! \n\nYour verification code is: {verificationCode}\n\n" +
                $"Please use this code to complete your registration.";
            
            string verificationSubject = "Email Verification Code";

            await SendEmailAsync(toEmail, verificationSubject, verificationText);
        }
    }
}