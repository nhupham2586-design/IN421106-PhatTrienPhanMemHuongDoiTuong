using EduHub.Domain.Enums;

namespace EduHub.Domain.Entities;

/// <summary>Phieu dang ky su kien. MemberId va EventId la khoa ngoai.</summary>
public sealed class Registration
{
    public Guid Id { get; private set; }
    public Guid MemberId { get; private set; }
    public Guid EventId { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public RegistrationStatus Status { get; private set; }

    private Registration(Guid memberId, Guid eventId)
    {
        Id = Guid.NewGuid();
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = DateTime.UtcNow;
        Status = RegistrationStatus.Pending;
    }

    public static Registration Create(Member member, Event evt, int registeredCount)
    {
        ArgumentNullException.ThrowIfNull(member);
        ArgumentNullException.ThrowIfNull(evt);

        if (!member.IsActive())
            throw new InvalidOperationException("Thanh vien khong hoat dong khong the dang ky");
        if (!evt.HasCapacity(registeredCount))
            throw new InvalidOperationException($"Su kien '{evt.Title}' da het cho");

        return new Registration(member.Id, evt.Id);
    }

    /// <summary>Chi phieu Pending moi duoc xac nhan.</summary>
    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
            throw new InvalidOperationException($"Khong the xac nhan phieu dang o trang thai {Status}");

        Status = RegistrationStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
            throw new InvalidOperationException("Phieu da bi huy");

        Status = RegistrationStatus.Cancelled;
    }

    public override string ToString() => $"Dang ky {Id.ToString()[..8]} ({Status})";
}
