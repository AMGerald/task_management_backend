using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Tasks;

namespace TaskManagement.Application.Services;

public class AttachmentQuotaService : IAttachmentQuotaService
{
    private const string QuantityAttachmentsPerTaskKey = "QUANTITY_FIELDS_PER_TASK";

    private readonly IMultiTableRepository _multiTableRepository;

    public AttachmentQuotaService(IMultiTableRepository multiTableRepository)
    {
        _multiTableRepository = multiTableRepository;
    }

    public async Task EnsureWithinLimitAsync(int attachmentsCount, CancellationToken cancellationToken = default)
    {
        var config = await _multiTableRepository.GetByKeyAsync(QuantityAttachmentsPerTaskKey, cancellationToken)
            ?? throw new InvalidOperationException($"Falta configurar '{QuantityAttachmentsPerTaskKey}' en la multitabla.");

        if (!int.TryParse(config.Value, out var maxAttachments))
            throw new InvalidOperationException($"El valor configurado para '{QuantityAttachmentsPerTaskKey}' no es un número válido.");

        if (attachmentsCount > maxAttachments)
            throw new InvalidOperationException($"Solo se permiten hasta {maxAttachments} archivo(s) por tarea.");
    }
}
