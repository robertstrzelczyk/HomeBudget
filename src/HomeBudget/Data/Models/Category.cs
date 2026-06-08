using System.ComponentModel.DataAnnotations;

namespace HomeBudget.Data.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = "";

    [Required]
    [MaxLength(60)]
    public string Name { get; set; } = "";

    public TransactionType Type { get; set; } = TransactionType.Expense;

    [MaxLength(20)]
    public string Color { get; set; } = "#1976d2";

    [MaxLength(60)]
    public string Icon { get; set; } = "Category";

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
