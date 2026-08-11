namespace ECommerce.Model.Communication
{
    public class MessageModel
    {
        public Guid Id {  get; set; }
        public string Message { get; set; }
        public DateTimeOffset SendedAt { get; set; }
        public bool? UpdatedAt { get; set; }
    }
}
