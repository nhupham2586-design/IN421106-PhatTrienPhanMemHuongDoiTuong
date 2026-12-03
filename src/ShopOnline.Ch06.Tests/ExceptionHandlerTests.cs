using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using ShopOnline.Ch06.API;
using ShopOnline.Ch06.Domain.Exceptions;

namespace ShopOnline.Ch06.Tests;

public class ExceptionHandlerTests
{
    [Fact]
    public async Task NotFoundException_Becomes404ProblemJson()
    {
        // Arrange
        var env = new Mock<IHostEnvironment>();
        env.SetupGet(e => e.EnvironmentName).Returns("Development");
        var handler = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance, env.Object);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        // Act
        var handled = await handler.TryHandleAsync(
            context, new NotFoundException("Sản phẩm không tồn tại."), default);

        // Assert
        Assert.True(handled);
        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);

        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        Assert.Contains("Không tìm thấy tài nguyên", body);
        Assert.Contains("traceId", body);
    }

    [Fact]
    public async Task ConflictException_Becomes409ProblemJson()
    {
        var env = new Mock<IHostEnvironment>();
        env.SetupGet(e => e.EnvironmentName).Returns("Development");
        var handler = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance, env.Object);
        var context = new DefaultHttpContext { Response = { Body = new MemoryStream() } };

        var handled = await handler.TryHandleAsync(
            context, new ConflictException("Đã đặt sản phẩm này."), default);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
    }
}
