namespace Beam.Entities.Users;

public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public bool IsExpired => DateTime.UtcNow >= ExpiryDate;
    public DateTime CreatedDate { get; set; }
    public DateTime? RevokedDate { get; set; }
    public string? ReplacedByToken { get; set; }
    public bool IsActive => RevokedDate == null && !IsExpired;

    public string UserId { get; set; } = string.Empty;
    public User? User { get; set; }

    public void Revoke(string newRefreshToken)
    {
        if (ReplacedByToken == null)
        {
            ReplacedByToken = newRefreshToken;
            RevokedDate = DateTime.UtcNow;
        }
    }
    public void Revoke()
    {
        if (ReplacedByToken == null)
        {
            RevokedDate = DateTime.UtcNow;
        }
    }
}
