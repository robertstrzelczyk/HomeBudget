using System.ComponentModel.DataAnnotations;

namespace HomeBudget.Data.Models;

public class RecurringTransaction
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = "";

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public TransactionType Type { get; set; }

    public decimal Amount { get; set; }

    [MaxLength(250)]
    public string? Description { get; set; }

    public RecurrenceInterval Interval { get; set; } = RecurrenceInterval.Monthly;

    public DateOnly NextRunDate { get; set; }

    public bool Active { get; set; } = true;
}
