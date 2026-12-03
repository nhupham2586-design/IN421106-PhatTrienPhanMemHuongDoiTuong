namespace EduHub.Domain.Entities;

/// <summary>Cau lac bo sinh vien.</summary>
public sealed class Club
{
    private readonly List<Member> _members = new();

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    // Chi xem: khong cho phep them/xoa truc tiep tu ben ngoai.
    public IReadOnlyList<Member> Members => _members.AsReadOnly();

    private Club(string name, string description)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        CreatedAt = DateTime.UtcNow;
    }

    public static Club Create(string name, string description = "")
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ten CLB khong duoc trong", nameof(name));

        return new Club(name.Trim(), description.Trim());
    }

    /// <summary>Them thanh vien, tu choi neu trung (US-01).</summary>
    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);

        if (_members.Any(m => m.Id == member.Id))
            throw new InvalidOperationException($"{member.Name} da la thanh vien cua CLB");

        _members.Add(member);
    }

    public bool HasMember(Member member) => _members.Any(m => m.Id == member.Id);

    public int MemberCount() => _members.Count;

    public override string ToString() => Name;
}
