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
            using var client = new SmtpClient(_host, _port) {
                Credentials = new NetworkCredential(_user, _pass),
                EnableSsl = true
            };

            var mail = new MailMessage(_user, _defaultRecipient) {
                Subject = $"B3 Alert: {ticker} {action}",
                Body = $"Price: R$ {price:F2}. Action: {action}."
            };

            client.Send(mail);
            Console.WriteLine($"✉️  Alert sent to {_defaultRecipient}");
        }
        catch (Exception ex) {
            Console.WriteLine($"⚠️  Email failed: {ex.Message}");
        }
    }
}
