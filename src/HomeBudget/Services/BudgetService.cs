using HomeBudget.Data;
using HomeBudget.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeBudget.Services;

public record CategoryTotal(string CategoryName, string Color, decimal Total);

public record MonthSummary(
    int Year,
    int Month,
    decimal Income,
    decimal Expense,
    IReadOnlyList<CategoryTotal> ExpenseByCategory,
    IReadOnlyList<CategoryTotal> IncomeByCategory)
{
    public decimal Balance => Income - Expense;
}

public record MonthlyTrendPoint(int Year, int Month, decimal Income, decimal Expense);

public class BudgetService(IDbContextFactory<ApplicationDbContext> dbFactory)
{
    public async Task<MonthSummary> GetMonthlySummaryAsync(string userId, int year, int month)
    {
        var start = new DateOnly(year, month, 1);
        var end = start.AddMonths(1);

        await using var db = await dbFactory.CreateDbContextAsync();
        var items = await db.Transactions
            .Where(t => t.UserId == userId && t.Date >= start && t.Date < end)
            .Include(t => t.Category)
            .ToListAsync();

        var income = items.Where(i => i.Type == TransactionType.Income).Sum(i => i.Amount);
        var expense = items.Where(i => i.Type == TransactionType.Expense).Sum(i => i.Amount);

        var expenseByCat = BuildBreakdown(items, TransactionType.Expense);
        var incomeByCat = BuildBreakdown(items, TransactionType.Income);

        return new MonthSummary(year, month, income, expense, expenseByCat, incomeByCat);
    }

    private static List<CategoryTotal> BuildBreakdown(List<Transaction> items, TransactionType type)
    {
        return items
            .Where(i => i.Type == type)
            .GroupBy(i => new
            {
                Name = i.Category != null ? i.Category.Name : "Bez kategorii",
                Color = i.Category != null ? i.Category.Color : "#9e9e9e"
            })
            .Select(g => new CategoryTotal(g.Key.Name, g.Key.Color, g.Sum(x => x.Amount)))
            .OrderByDescending(c => c.Total)
            .ToList();
    }

    public async Task<List<MonthlyTrendPoint>> GetTrendAsync(string userId, int months)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var firstMonth = new DateOnly(today.Year, today.Month, 1).AddMonths(-(months - 1));

        await using var db = await dbFactory.CreateDbContextAsync();
        var items = await db.Transactions
            .Where(t => t.UserId == userId && t.Date >= firstMonth)
            .Select(t => new { t.Date, t.Type, t.Amount })
            .ToListAsync();

        var list = new List<MonthlyTrendPoint>();
        for (var i = 0; i < months; i++)
        {
            var m = firstMonth.AddMonths(i);
            var monthItems = items.Where(x => x.Date.Year == m.Year && x.Date.Month == m.Month).ToList();
            list.Add(new MonthlyTrendPoint(
                m.Year,
                m.Month,
                monthItems.Where(x => x.Type == TransactionType.Income).Sum(x => x.Amount),
                monthItems.Where(x => x.Type == TransactionType.Expense).Sum(x => x.Amount)));
        }

        return list;
    }
}
