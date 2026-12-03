using ShopOnline.Ch05.Application.Auth;

namespace ShopOnline.Ch05.Infrastructure.Security;

public sealed class SystemClock : IClock
{
    public DateTimeOffset GetUtcNow() => DateTimeOffset.UtcNow;
}
