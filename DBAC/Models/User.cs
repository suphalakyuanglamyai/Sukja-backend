using System.ComponentModel.DataAnnotations.Schema;

public class User
{
    public int Id { get; set; }

    [Column("full_name")]
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    [Column("phone_number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Column("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [Column("last_name")]
    public string LastName { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("level_code")]
    public decimal LevelCode { get; set; }

    [Column("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;
}