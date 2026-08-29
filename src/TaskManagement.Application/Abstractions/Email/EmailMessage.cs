namespace TaskManagement.Application.Abstractions.Email;

public record EmailMessage(string ToEmail, string Subject, string HtmlBody);
