using EduHub.Domain.Enums;

namespace EduHub.Domain.Entities;

/// <summary>Diem danh tai su kien. RegistrationId la khoa ngoai.</summary>
public sealed class CheckIn
{
    public Guid Id { get; private set; }
    public Guid RegistrationId { get; private set; }
    public DateTime CheckedInAt { get; private set; }
    public string Method { get; private set; } = null!;

    private CheckIn(Guid registrationId, string method)
    {
        Id = Guid.NewGuid();
        RegistrationId = registrationId;
        CheckedInAt = DateTime.UtcNow;
        Method = method;
    }

    /// <summary>US-03: chi phieu Confirmed moi duoc check-in.</summary>
    public static CheckIn Create(
        Registration registration, string method = CheckInMethod.Manual)
    {
        ArgumentNullException.ThrowIfNull(registration);

        if (registration.Status != RegistrationStatus.Confirmed)
            throw new InvalidOperationException("Chi phieu Confirmed moi duoc check-in");
        if (string.IsNullOrWhiteSpace(method))
            throw new ArgumentException("Phuong thuc check-in khong duoc trong", nameof(method));

        return new CheckIn(registration.Id, method);
    }

    public string Summary() =>
        $"Check-in {Id.ToString()[..8]} luc {CheckedInAt:HH:mm:ss} bang {Method}";
}
