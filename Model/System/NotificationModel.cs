using ECommerce.Enums;

namespace ECommerce.Model.System
{
    public class NotificationModel 
    {
        public Guid Id { get; set; }
        public Guid ReceiverId { get; set; }
        public string Title { get; set; }
        public string Information { get; set; }
        public NotificationType NotificationType { get; set; }
        public bool IsRead { get; set; }
        public DateTimeOffset? ReadAt { get; set; }
        public string? ReferenceType { get; set; }   // "Payment", "Contract", "Message"
        public Guid? ReferenceId { get; set; }        // Id do Payment/Contract/Message relacionado
        public string? MetadataJson { get; set; }
    }
}
