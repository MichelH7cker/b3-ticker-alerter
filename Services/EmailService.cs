namespace B3Monitor.Services;

using System.Net;
using System.Net.Mail;

public class EmailService {
    private readonly string _host;
    private readonly int _port;
    private readonly string _user;
    private readonly string _pass;
    private readonly string _defaultRecipient;

    public EmailService(string host, int port, string user, string pass, string defaultRecipient) {
        _host = host;
        _port = port;
        _user = user;
        _pass = pass;
        _defaultRecipient = defaultRecipient;
    }

    public void SendAlert(string ticker, decimal price, string action) {
        try {
            string templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", "AlertTemplate.html");
            string htmlBody = File.ReadAllText(templatePath);

            htmlBody = htmlBody.Replace("{{Ticker}}", ticker)
                               .Replace("{{Price}}", price.ToString("F2"))
                               .Replace("{{Action}}", action)
                               .Replace("{{ActionClass}}", action.ToLower())
                               .Replace("{{Time}}", DateTime.Now.ToString("HH:mm:ss"));

            using var client = new SmtpClient(_host, _port) {
                Credentials = new NetworkCredential(_user, _pass),
                EnableSsl = true
            };

            var mail = new MailMessage(_user, _defaultRecipient) {
                Subject = $"🚨 B3 Alert: {ticker} is at R$ {price:F2} ({action})",
                Body = htmlBody,
                IsBodyHtml = true
            };

            client.Send(mail);
            Console.WriteLine($"✉️  Prettier HTML Alert sent to {_defaultRecipient}");
        } catch (Exception ex) {
            Console.WriteLine($"⚠️  Email failed: {ex.Message}");
        }
    }

}
