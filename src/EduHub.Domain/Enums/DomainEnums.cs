namespace EduHub.Domain.Enums;

/// <summary>Trang thai cua thanh vien.</summary>
public enum MemberStatus
{
    Active,
    Suspended
}

/// <summary>Vong doi cua phieu dang ky: Pending -> Confirmed -> Check-in, hoac Cancel.</summary>
public enum RegistrationStatus
{
    Pending,
    Confirmed,
    Cancelled
}

/// <summary>Phuong thuc diem danh duoc ho tro.</summary>
public static class CheckInMethod
{
    public const string Manual = "Manual";
    public const string QR = "QR";
}
