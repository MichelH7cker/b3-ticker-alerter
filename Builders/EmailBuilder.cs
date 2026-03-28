namespace B3Monitor.Builders;

using B3Monitor.Services;

public class EmailBuilder
{
    private string _host = string.Empty;
    private int _port = 587; // default Gmail/TLS port
    private string _user = string.Empty;
    private string _pass = string.Empty;
    private string _defaultRecipient = string.Empty;

    public EmailBuilder WithSmtpServer(string? host) {
        _host = host ?? throw new ArgumentNullException(nameof(host));
        return this;
    }

    public EmailBuilder WithPort(int port) {
        _port = port;
        return this;
    }

    public EmailBuilder WithCredentials(string? user, string? pass) {
        _user = user ?? "";
        _pass = pass ?? "";
        return this;
    }

    public EmailBuilder WithDefaultRecipient(string? recipient) {
        _defaultRecipient = recipient ?? "";
        return this;
    }

    public EmailService Build() {
        if (string.IsNullOrEmpty(_host)) throw new InvalidOperationException("SMTP Host must be configured.");
        
        return new EmailService(_host, _port, _user, _pass, _defaultRecipient);
    }
}
