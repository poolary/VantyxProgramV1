namespace ECommerce.Model.System
{
    public class RatingModel
    {
        public Guid Id { get; set; }
        public byte Rating { get; set; }
        public byte ServiceRating { get; set; }
        public Guid RatingOfId { get; set; }
    }
}
