using FinanceApp.Domain.Enums;

namespace FinanceApp.Application.DTOs;

public class TransactionResponseDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public Category Category { get; set; }
    public bool IsIncome { get; set; }
    public bool IsInstallment { get; set; }
    public Guid UserId { get; set; }
}