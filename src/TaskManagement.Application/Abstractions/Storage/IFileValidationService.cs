using TaskManagement.Application.Common;

namespace TaskManagement.Application.Abstractions.Storage;

public interface IFileValidationService
{
    void Validate(FileUploadInput file);
}
