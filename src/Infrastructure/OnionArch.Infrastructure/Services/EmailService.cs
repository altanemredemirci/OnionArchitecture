namespace OnionArch.Infrastructure.Services;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
}

public class EmailService : IEmailService
{
    public async Task SendEmailAsync(string to, string subject, string body)
    {
        // Gerçek bir e-posta servisi entegrasyonu burada yapılır.
        // Örnek: SMTP, SendGrid, Mailgun, vb.
        await Task.CompletedTask;
        Console.WriteLine($"[EmailService] E-posta gönderildi → Kime: {to}, Konu: {subject}");
    }
}
