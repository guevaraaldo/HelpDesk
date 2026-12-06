using HelpDesk.Domain.Commons;
using HelpDesk.Domain.Exceptions;

namespace HelpDesk.Domain.Entities;

public class TicketAttachment: AuditableEntity
{
    public Guid Id { get; private set; }
    public Guid TicketId { get; private set; }
    public Ticket? Ticket { get; private set; }
    public string UploadedById { get; private set; } = null!;
    public string FileName { get; private set; } = null!;
    public string FilePath { get; private set; } = null!;
    public string ContentType { get; private set; } = null!;
    public long FileSize { get; private set; }

    private TicketAttachment()
    {
        // Required by EF 
    }

    internal TicketAttachment(Guid ticketId, string uploadedById, string fileName, string filePath, string contentType, long fileSize)
    {
        if (ticketId == Guid.Empty)
            throw new BusinessRuleException("El ID del ticket es obligatorio.");
        if (string.IsNullOrWhiteSpace(uploadedById))
            throw new BusinessRuleException("El ID del usuario que sube el archivo es obligatorio.");
        if (string.IsNullOrWhiteSpace(fileName))
            throw new BusinessRuleException("El nombre del archivo es obligatorio.");
        if (string.IsNullOrWhiteSpace(filePath))
            throw new BusinessRuleException("La ruta del archivo es obligatoria.");
        if (string.IsNullOrWhiteSpace(contentType))
            throw new BusinessRuleException("El tipo de contenido es obligatorio.");
        if (fileSize <= 0)
            throw new BusinessRuleException("El tamaño del archivo debe ser mayor a cero.");

        Id = Guid.CreateVersion7();
        TicketId = ticketId;
        UploadedById = uploadedById;
        FileName = fileName.Trim();
        FilePath = filePath.Trim();
        ContentType = contentType.Trim();
        FileSize = fileSize;
    }
}
