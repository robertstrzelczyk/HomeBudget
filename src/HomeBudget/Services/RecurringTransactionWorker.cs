using HomeBudget.Data;
using HomeBudget.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeBudget.Services;

public class RecurringTransactionWorker(
    IServiceProvider services,
    ILogger<RecurringTransactionWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        using var timer = new PeriodicTimer(TimeSpan.FromHours(12));
        do
        {
            try
            {
                await ProcessDueAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Błąd podczas generowania transakcji cyklicznych.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ProcessDueAsync(CancellationToken ct)
    {
        await using var scope = services.CreateAsyncScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
        await using var db = await factory.CreateDbContextAsync(ct);

        var today = DateOnly.FromDateTime(DateTime.Today);
        var due = await db.RecurringTransactions
            .Where(r => r.Active && r.NextRunDate <= today)
            .ToListAsync(ct);

        if (due.Count == 0)
        {
            return;
        }

        foreach (var r in due)
        {
            while (r.NextRunDate <= today)
            {
                db.Transactions.Add(new Transaction
                {
                    UserId = r.UserId,
                    CategoryId = r.CategoryId,
                    Type = r.Type,
                    Amount = r.Amount,
                    Date = r.NextRunDate,
                    Description = r.Description
                });

                r.NextRunDate = Advance(r.NextRunDate, r.Interval);
            }
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Wygenerowano transakcje dla {Count} pozycji cyklicznych.", due.Count);
    }

    public static DateOnly Advance(DateOnly date, RecurrenceInterval interval) => interval switch
    {
        RecurrenceInterval.Daily => date.AddDays(1),
        RecurrenceInterval.Weekly => date.AddDays(7),
        RecurrenceInterval.Monthly => date.AddMonths(1),
        _ => date.AddMonths(1)
    };
}
