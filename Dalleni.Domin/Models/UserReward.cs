namespace Dalleni.Domin.Models;

/// <summary>A badge awarded to a user. Unique per (UserId, Code).</summary>
public class UserReward
{
    private UserReward() { }

    public UserReward(Guid userId, string code)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Code = code;
        EarnedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public DateTime EarnedAt { get; private set; }
}
