using System.Net;
using System.Net.Mail;
using System.Net.NetworkInformation;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace DentalHealthTracker.Services.Helpers
{
    public class EmailHelper
    {
        private readonly IConfiguration _configuration;

        public EmailHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendWelcome(string toEmail, string fullName)
        {
            var host = _configuration["SmtpSettings:Host"]!;
            var port = int.Parse(_configuration["SmtpSettings:Port"]!);
            var userName = _configuration["SmtpSettings:UserName"]!;
            var password = _configuration["SmtpSettings:Password"]!;
            var senderName = _configuration["SmtpSettings:SenderName"]!;

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(userName, password),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(userName, senderName),
                Subject = "Kaydınız başarıyla oluşturuldu.",
                Body = $@"
                    <div style='font-family: Arial, sans-serif;'>
                        <h2>Hoş geldin, {fullName}!</h2>
                        <p> Ağız ve Diş Sağlığı Takip Uygulaması'na kaydınız başarıyla uygulanmıştır.</p>
                        <p> Artık hedeflerini uygulayabilir, günlük durumunu takip edebilir ve sağlık notlarını ekleyebilirsin.</p>
                        <br/>
                        <p>İyi günler dileriz!</p>
                    </div>",
                    IsBodyHtml = true
            };
            mail.To.Add(toEmail);
            client.Send(mail);
        }
    }
}