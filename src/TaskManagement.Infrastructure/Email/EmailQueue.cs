using System.Threading.Channels;
using TaskManagement.Application.Abstractions.Email;

namespace TaskManagement.Infrastructure.Email;

public class EmailQueue : IEmailSender
{
    private readonly Channel<EmailMessage> _channel = Channel.CreateUnbounded<EmailMessage>();

    public ChannelReader<EmailMessage> Reader => _channel.Reader;

    public async Task EnqueueAsync(EmailMessage message, CancellationToken cancellationToken = default)
        => await _channel.Writer.WriteAsync(message, cancellationToken);
}
