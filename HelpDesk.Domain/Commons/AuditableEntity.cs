namespace HelpDesk.Domain.Commons
{
    public class AuditableEntity
    {
        public string? CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
