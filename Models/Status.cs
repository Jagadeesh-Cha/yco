namespace YCompany.Core.Models;

public record Status(
    int StatusId,
    string StatusName,
    string? DisplayName,
    string EntityType,
    string? Description
);
