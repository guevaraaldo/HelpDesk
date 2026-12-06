using HelpDesk.Domain.Commons;
using HelpDesk.Domain.Enums;
using HelpDesk.Domain.Exceptions;

namespace HelpDesk.Domain.Entities;

public class Ticket : AuditableEntity
{
    public Guid Id { get; private set; }
    public string TicketNumber { get; private set; } = null!;
    public string Subject { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string RequesterId { get; private set; } = null!;
    public string? AssignedToId { get; private set; }
    public int CategoryId { get; private set; }
    public Category? Category { get; private set; }
    public TicketStatus Status { get; private set; }
    public TicketPriority Priority { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }

    private readonly List<TicketComment> _comments = new();
    public IReadOnlyCollection<TicketComment> Comments => _comments.AsReadOnly();

    private readonly List<TicketAttachment> _attachments = new();
    public IReadOnlyCollection<TicketAttachment> Attachments => _attachments.AsReadOnly();

    private readonly List<TicketHistory> _history = new();
    public IReadOnlyCollection<TicketHistory> History => _history.AsReadOnly();


    private Ticket()
    {
        // Required by EF  
    }

    public Ticket(string ticketNumber, string subject, string description, string requesterId, int categoryId, TicketPriority priority = TicketPriority.Medium)
    {
        if (string.IsNullOrWhiteSpace(ticketNumber))
            throw new BusinessRuleException("El número de ticket es obligatorio.");
        if (string.IsNullOrWhiteSpace(subject))
            throw new BusinessRuleException("El asunto es obligatorio.");
        if (string.IsNullOrWhiteSpace(description))
            throw new BusinessRuleException("La descripción es obligatoria.");
        if (string.IsNullOrWhiteSpace(requesterId))
            throw new BusinessRuleException("El solicitante es obligatorio.");
        if (categoryId <= 0)
            throw new BusinessRuleException("La categoría no es válida.");

        Id = Guid.CreateVersion7(); 
        TicketNumber = ticketNumber.Trim();
        Subject = subject.Trim();
        Description = description.Trim();
        RequesterId = requesterId;
        CategoryId = categoryId;
        Priority = priority;
        Status = TicketStatus.Open;

        _history.Add(new TicketHistory(Id, requesterId, nameof(Status), null, Status.ToString()));
    }

    public void AddComment(string userId, string message, bool isInternal = false)
    {
        if (Status == TicketStatus.Closed)
            throw new BusinessRuleException("No se pueden agregar comentarios a un ticket cerrado.");

        _comments.Add(new TicketComment(Id, userId, message, isInternal));
    }

    public void AddAttachment(string uploadedById, string fileName, string filePath, string contentType, long fileSize)
    {
        if (Status == TicketStatus.Closed)
            throw new BusinessRuleException("No se pueden adjuntar archivos a un ticket cerrado.");

        _attachments.Add(new TicketAttachment(Id, uploadedById, fileName, filePath, contentType, fileSize));
    }

    public void AssignTo(string agentId, string performedById)
    {
        if (string.IsNullOrWhiteSpace(agentId))
            throw new BusinessRuleException("El ID del agente es obligatorio.");
        if (Status == TicketStatus.Closed)
            throw new BusinessRuleException("No se puede asignar un ticket cerrado.");

        if (AssignedToId != agentId)
        {
            _history.Add(new TicketHistory(Id, performedById, nameof(AssignedToId), AssignedToId, agentId));
            AssignedToId = agentId;
        }

        if (Status is TicketStatus.Open or TicketStatus.Reopened)
        {
            _history.Add(new TicketHistory(Id, performedById, nameof(Status), Status.ToString(), TicketStatus.InProgress.ToString()));
            Status = TicketStatus.InProgress;
        }
    }

    public void Resolve(string performedById)
    {
        if (Status == TicketStatus.Closed)
            throw new BusinessRuleException("El ticket ya está cerrado.");
        if (Status == TicketStatus.Resolved)
            throw new BusinessRuleException("El ticket ya está resuelto.");

        _history.Add(new TicketHistory(Id, performedById, nameof(Status), Status.ToString(), TicketStatus.Resolved.ToString()));
        Status = TicketStatus.Resolved;
        ResolvedAt = DateTime.UtcNow;
    }

    public void Close(string performedById)
    {
        if (Status == TicketStatus.Closed)
            throw new BusinessRuleException("El ticket ya está cerrado.");

        _history.Add(new TicketHistory(Id, performedById, nameof(Status), Status.ToString(), TicketStatus.Closed.ToString()));
        Status = TicketStatus.Closed;
        ClosedAt = DateTime.UtcNow;
    }

    public void Reopen(string performedById)
    {
        if (Status is not (TicketStatus.Closed or TicketStatus.Resolved))
            throw new BusinessRuleException("Solo se pueden reabrir tickets cerrados o resueltos.");

        _history.Add(new TicketHistory(Id, performedById, nameof(Status), Status.ToString(), TicketStatus.Reopened.ToString()));
        Status = TicketStatus.Reopened;
        ResolvedAt = null;
        ClosedAt = null;
    }
}
