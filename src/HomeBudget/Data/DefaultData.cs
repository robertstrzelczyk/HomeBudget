using HomeBudget.Data.Models;

namespace HomeBudget.Data;

public static class DefaultData
{
    public static IEnumerable<Category> CategoriesFor(string userId)
    {
        return new[]
        {
            new Category { UserId = userId, Name = "Jedzenie",     Type = TransactionType.Expense, Color = "#ef5350", Icon = "Restaurant" },
            new Category { UserId = userId, Name = "Transport",    Type = TransactionType.Expense, Color = "#42a5f5", Icon = "DirectionsCar" },
            new Category { UserId = userId, Name = "Mieszkanie",   Type = TransactionType.Expense, Color = "#ab47bc", Icon = "Home" },
            new Category { UserId = userId, Name = "Rozrywka",     Type = TransactionType.Expense, Color = "#ffa726", Icon = "SportsEsports" },
            new Category { UserId = userId, Name = "Zdrowie",      Type = TransactionType.Expense, Color = "#26a69a", Icon = "LocalHospital" },
            new Category { UserId = userId, Name = "Inne wydatki", Type = TransactionType.Expense, Color = "#78909c", Icon = "Category" },
            new Category { UserId = userId, Name = "Wynagrodzenie",Type = TransactionType.Income,  Color = "#66bb6a", Icon = "Payments" },
            new Category { UserId = userId, Name = "Inne wpływy",  Type = TransactionType.Income,  Color = "#9ccc65", Icon = "Savings" },
        };
    }
}
