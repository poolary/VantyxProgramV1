using System.ComponentModel.DataAnnotations;

namespace ECommerce.Model.Communication
{
    public class UserMessageModel
    {
        [Key]
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }
        public MessageModel Message { get; set; }
    }
}
