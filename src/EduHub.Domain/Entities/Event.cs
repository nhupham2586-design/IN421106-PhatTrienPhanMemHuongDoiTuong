namespace EduHub.Domain.Entities;

/// <summary>Su kien do mot CLB to chuc. ClubId la khoa ngoai.</summary>
public sealed class Event
{
    public Guid Id { get; private set; }
    public Guid ClubId { get; private set; }
    public string Title { get; private set; } = null!;
    public DateTime Date { get; private set; }
    public int Capacity { get; private set; }
    public bool IsOnline { get; private set; }

    private Event(Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        Id = Guid.NewGuid();
        ClubId = clubId;
        Title = title;
        Date = date;
        Capacity = capacity;
        IsOnline = isOnline;
    }

    public static Event Create(
        Guid clubId, string title, DateTime date, int capacity, bool isOnline = false)
    {
        if (clubId == Guid.Empty)
            throw new ArgumentException("ClubId khong hop le", nameof(clubId));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Tieu de khong duoc trong", nameof(title));
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Suc chua phai lon hon 0");

        return new Event(clubId, title.Trim(), date, capacity, isOnline);
    }

    /// <summary>US-02: con cho dang ky khi so nguoi dang ky chua dat suc chua.</summary>
    public bool HasCapacity(int registeredCount) => registeredCount < Capacity;

    public string GetLocation() => IsOnline ? "Link hop online" : "Phong A101";

    public override string ToString() => Title;
}
