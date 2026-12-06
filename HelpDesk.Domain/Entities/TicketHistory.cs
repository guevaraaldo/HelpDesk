using HelpDesk.Domain.Exceptions;

namespace HelpDesk.Domain.Entities
{
    public class TicketHistory
    {
        public Guid Id { get; private set; }
        public Guid TicketId { get; private set; }
        public Ticket? Ticket { get; private set; }
        public string ChangedById { get; private set; } = null!;
        public string FieldChanged { get; private set; } = null!;
        public string? OldValue { get; private set; }
        public string? NewValue { get; private set; }
        public DateTime ChangedAt { get; private set; }

        private TicketHistory()
        {
            // Required by EF
        }

        internal TicketHistory(Guid ticketId, string changedById, string fieldChanged, string? oldValue, string? newValue)
        {
            if (ticketId == Guid.Empty)
                throw new BusinessRuleException("El ID del ticket es obligatorio.");
            if (string.IsNullOrWhiteSpace(changedById))
                throw new BusinessRuleException("El ID del usuario que realiza el cambio es obligatorio.");
            if (string.IsNullOrWhiteSpace(fieldChanged))
                throw new BusinessRuleException("El campo modificado es obligatorio.");

            Id = Guid.CreateVersion7();
            TicketId = ticketId;
            ChangedById = changedById;
            FieldChanged = fieldChanged.Trim();
            OldValue = oldValue?.Trim();
            NewValue = newValue?.Trim();
            ChangedAt = DateTime.UtcNow;
        }
    }
}
