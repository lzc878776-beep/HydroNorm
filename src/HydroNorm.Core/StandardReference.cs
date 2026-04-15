namespace HydroNorm.Core;

public sealed record StandardReference
{
    public StandardReference(string code, string title, string? description = null)
    {
        Code = Validation.Required(code, nameof(code));
        Title = Validation.Required(title, nameof(title));
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    public string Code { get; }

    public string Title { get; }

    public string? Description { get; }
}
