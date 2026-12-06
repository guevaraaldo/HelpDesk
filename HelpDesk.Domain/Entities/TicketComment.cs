using HelpDesk.Domain.Commons;
using HelpDesk.Domain.Exceptions;

namespace HelpDesk.Domain.Entities;

public class TicketComment: AuditableEntity
{
    public Guid Id { get; private set; }
    public Guid TicketId { get; private set; }
    public Ticket? Ticket { get; private set; } 
    public string UserId { get; private set; } = null!;
    public string Message { get; private set; } = null!;
    public bool IsInternal { get; private set; }

    private TicketComment()
    {
        // Required by EF 
    }

    internal TicketComment(Guid ticketId, string userId, string message, bool isInternal = false)
    {
        if (ticketId == Guid.Empty)
            throw new BusinessRuleException("El ID del ticket es obligatorio.");
        if (string.IsNullOrWhiteSpace(userId))
            throw new BusinessRuleException("El ID del usuario es obligatorio.");
       ValidateMessage(message);

        Id = Guid.CreateVersion7();
        TicketId = ticketId;
        UserId = userId;
        Message = message.Trim();
        IsInternal = isInternal;
    }

    private static void ValidateMessage(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            throw new BusinessRuleException("El mensaje es obligatorio.");
    }

    public void UpdateMessage(string message)
    {
        ValidateMessage(message);

        Message = message.Trim();
    }

    public void MarkAsInternal() => IsInternal = true;
    public void MakePublic() => IsInternal = false;
}
