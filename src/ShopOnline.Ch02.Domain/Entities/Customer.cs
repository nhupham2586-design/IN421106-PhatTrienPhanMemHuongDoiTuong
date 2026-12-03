namespace ShopOnline.Ch02.Domain.Entities;

public enum CustomerStatus
{
    Active,
    Suspended
}

/// <summary>Khách hàng — entity có luật nghiệp vụ, không phải data bag.</summary>
public class Customer
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public CustomerStatus Status { get; private set; }

    // Chỉ có một cửa vào: Create(). new Customer() bị chặn.
    private Customer() { }

    public static Customer Create(string fullName, string email, string phone)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Họ tên không được trống", nameof(fullName));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email không hợp lệ", nameof(email));
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Số điện thoại không được trống", nameof(phone));

        return new Customer
        {
            Id = Guid.NewGuid(),
            FullName = fullName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Phone = phone.Trim(),
            CreatedAt = DateTime.UtcNow,
            Status = CustomerStatus.Active
        };
    }

    public bool IsActive() => Status == CustomerStatus.Active;

    public void Suspend()
    {
        if (Status == CustomerStatus.Suspended)
            throw new InvalidOperationException("Khách hàng đã bị ngừng trước đó");
        Status = CustomerStatus.Suspended;
    }

    public override string ToString() => $"{FullName} <{Email}>";
}
