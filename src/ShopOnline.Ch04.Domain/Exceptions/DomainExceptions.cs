namespace ShopOnline.Ch04.Domain.Exceptions;

/// <summary>Lỗi nghiệp vụ do Application ném; API đổi thành ProblemDetails.</summary>
public abstract class DomainException(string message) : Exception(message);

/// <summary>Không tìm thấy tài nguyên → 404.</summary>
public sealed class NotFoundException(string message) : DomainException(message);

/// <summary>Trùng dữ liệu (đơn đặt trùng) → 409.</summary>
public sealed class ConflictException(string message) : DomainException(message);

/// <summary>Vi phạm luật nghiệp vụ (hết hàng, capacity...) → 400.</summary>
public sealed class BusinessRuleException(string message) : DomainException(message);
