namespace LitnerBox.Core.Models;

public class ReviewLog
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public Guid UserId { get; set; }
    public int Quality { get; set; }
    public DateTime ReviewedAt { get; set; }
}
