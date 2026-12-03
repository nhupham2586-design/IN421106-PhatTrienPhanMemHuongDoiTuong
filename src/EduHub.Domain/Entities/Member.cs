using EduHub.Domain.Enums;

namespace EduHub.Domain.Entities;

/// <summary>Sinh vien / thanh vien cua EduHub.</summary>
public sealed class Member
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string StudentCode { get; private set; } = null!;
    public DateTime JoinedAt { get; private set; }
    public MemberStatus Status { get; private set; }

    // Chi co factory Create() duoc phep tao Member.
    private Member(string name, string email, string studentCode)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        StudentCode = studentCode;
        JoinedAt = DateTime.UtcNow;
        Status = MemberStatus.Active;
    }

    public static Member Create(string name, string email, string studentCode)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ten khong duoc trong", nameof(name));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email sai dinh dang", nameof(email));
        if (string.IsNullOrWhiteSpace(studentCode))
            throw new ArgumentException("Ma so sinh vien khong duoc trong", nameof(studentCode));

        return new Member(
            name.Trim(),
            email.Trim().ToLowerInvariant(),
            studentCode.Trim().ToUpperInvariant());
    }

    public bool IsActive() => Status == MemberStatus.Active;

    public void Deactivate() => Status = MemberStatus.Suspended;

    public override string ToString() => $"{Name} ({StudentCode})";
}
