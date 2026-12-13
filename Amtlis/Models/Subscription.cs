namespace Amtlis.Models;

public class Subscription
{
    public Guid SubscriberUserId { get; set; }
    public User SubscriberUser { get; set; } = null!;

    public Guid ChannelId { get; set; }
    public Channel Channel { get; set; } = null!;

    public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
}
