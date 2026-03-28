namespace B3Monitor.Services;

using System;
using System.Net;
using System.Net.Mail;

public class EmailService
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _userName;
    private readonly string _password;

    public EmailService(string host, int port, string userName, string password)
    {
        _host = host;
        _port = port;
        _userName = userName;
        _password = password;
    }

    public void SendAlert(string recipient, string ticker, decimal price, string action)
    {
        try
        {
            var subject = $"B3 Alert: {action} condition reached for {ticker}";
            var body = $"The current price of {ticker} is R$ {price:F2}.\n" +
                       $"This meets your criteria to {action.ToLower()}.";

            using var client = new SmtpClient(_host, _port)
            {
                Credentials = new NetworkCredential(_userName, _password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_userName),
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };

            mailMessage.To.Add(recipient);

            client.Send(mailMessage);
            Console.WriteLine($"✉️  Email alert sent successfully to {recipient}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️  Error sending email: {ex.Message}");
        }
    }
}
