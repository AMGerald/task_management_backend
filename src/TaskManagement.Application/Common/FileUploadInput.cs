namespace TaskManagement.Application.Common;

public record FileUploadInput(Stream Content, string FileName, string ContentType, long Length);
