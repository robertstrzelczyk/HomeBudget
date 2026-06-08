using System.ComponentModel.DataAnnotations;

namespace HomeBudget.Data.Models;

public class Transaction
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = "";

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public TransactionType Type { get; set; }

    public decimal Amount { get; set; }

    public DateOnly Date { get; set; }

    [MaxLength(250)]
    public string? Description { get; set; }
}
