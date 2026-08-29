namespace TaskManagement.Application.Abstractions.Tasks;

public interface IAttachmentQuotaService
{
    Task EnsureWithinLimitAsync(int attachmentsCount, CancellationToken cancellationToken = default);
}
