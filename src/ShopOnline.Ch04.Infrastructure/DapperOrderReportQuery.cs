using Dapper;
using Microsoft.EntityFrameworkCore;
using ShopOnline.Ch04.Application.Dtos;

namespace ShopOnline.Ch04.Infrastructure;

/// <summary>
/// Dapper cho truy van bao cao co LEFT JOIN + GROUP BY (slide 4.2).
/// Luon tham so hoa (@minItems), khong noi chuoi -> chong SQL injection.
/// </summary>
public sealed class DapperOrderReportQuery(ShopOnlineDbContext db) : IOrderReportQuery
{
    private const string Sql = """
        SELECT p."Name" AS "ProductName",
               COUNT(oi."Id") AS "ItemsSold",
               COALESCE(SUM(oi."UnitPrice" * oi."Quantity"), 0) AS "Revenue"
        FROM products p
        LEFT JOIN order_items oi ON oi."ProductId" = p."Id"
        GROUP BY p."Id", p."Name"
        HAVING COUNT(oi."Id") >= @minItems
        ORDER BY "ItemsSold" DESC, "ProductName"
        """;

    public async Task<IReadOnlyList<OrderReportRow>> GetSummaryAsync(
        int minItems, CancellationToken ct = default)
    {
        var connection = db.Database.GetDbConnection();
        var rows = await connection.QueryAsync<OrderReportRow>(
            new CommandDefinition(Sql, new { minItems }, cancellationToken: ct));
        return rows.AsList().AsReadOnly();
    }
}
