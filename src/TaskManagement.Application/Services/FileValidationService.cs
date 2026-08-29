using FluentValidation;
using FluentValidation.Results;
using TaskManagement.Application.Abstractions.Storage;
using TaskManagement.Application.Common;

namespace TaskManagement.Application.Services;

public class FileValidationService : IFileValidationService
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf",
        ".doc", ".docx",
        ".md",
        ".jpg", ".jpeg", ".png", ".gif", ".webp",
        ".xls", ".xlsx"
    };

    public void Validate(FileUploadInput file)
    {
        var extension = Path.GetExtension(file.FileName);

        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            throw new ValidationException(new[]
            {
                new ValidationFailure(nameof(file), "Tipo de archivo no permitido. Solo se aceptan PDF, Word, Markdown, imágenes y Excel.")
            });

        if (file.Length > MaxFileSizeBytes)
            throw new ValidationException(new[]
            {
                new ValidationFailure(nameof(file), "El archivo supera el tamaño máximo permitido de 10 MB.")
            });
    }
}
