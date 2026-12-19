using GymManagmentSystem.Services.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
namespace GymManagmentSystem.MailHelper
{
    public class MailService : Services.Interfaces.IMailService
    {
        private readonly MailHelper.MailSettings _mailSettings;

        public MailService(IOptions<MailSettings> options)
        {
           _mailSettings = options.Value;
        }
        public async Task SendEmail(Email email)
        {
            //1) Build the Message
            var mail = new MimeMessage { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_mailSettings.DisplayName , _mailSettings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };

            Console.WriteLine($"Email: {_mailSettings.Email}");
            Console.WriteLine($"Host: {_mailSettings.Host}");
            Console.WriteLine($"Port: {_mailSettings.Port}");
            Console.WriteLine($"Password Loaded: {!string.IsNullOrWhiteSpace(_mailSettings.Password)}");
            Console.WriteLine($"Password Length: {_mailSettings.Password?.Length}");
            //2) Conntection with SmtpServer  
            using var smtp = new MailKit.Net.Smtp.SmtpClient();  //MailKit.Net.Smtp


            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
