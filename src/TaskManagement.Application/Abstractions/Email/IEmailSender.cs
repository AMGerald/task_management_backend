namespace TaskManagement.Application.Abstractions.Email;

public interface IEmailSender
{
    Task EnqueueAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
