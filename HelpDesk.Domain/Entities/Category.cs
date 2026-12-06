using HelpDesk.Domain.Commons;
using HelpDesk.Domain.Exceptions;

namespace HelpDesk.Domain.Entities;

public class Category: AuditableEntity
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public bool IsActive { get; private set; }

    private Category()
    {
        // Required by EF
    }

    public Category(string name, string description)
    {
        ValidateName(name);
        ValidateDescription(description);

        Id = Guid.CreateVersion7();
        Name = name.Trim();
        Description = description.Trim();
        IsActive = true;
    }

   private void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException($"El {nameof(name)} es obligatorio.");
        }
    }

    public void UpdateName(string name)
    {
        ValidateName(name);
        Name = name;
    }

    private void ValidateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new BusinessRuleException($"La {nameof(description)} es obligatoria.");
        }
    }

    public void UpdateDescription(string description)
    {
        ValidateDescription(description);
        Description = description;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}


