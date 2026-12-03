using ShopOnline.Ch06.Application.Auth;

namespace ShopOnline.Ch06.Infrastructure.Security;

public sealed class SystemClock : IClock
{
    public DateTimeOffset GetUtcNow() => DateTimeOffset.UtcNow;
}
