using FinanceApp.Application.DTOs;
using FinanceApp.Application.Interfaces;
using FinanceApp.Domain.Entities;

namespace FinanceApp.Application.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repository;

    public TransactionService(ITransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TransactionResponseDto>> GetAllByUserIdAsync(Guid userId)
    {
        var transactions = await _repository.GetAllByUserIdAsync(userId);
        return transactions.Select(t => new TransactionResponseDto
        {
            Id = t.Id,
            Amount = t.Amount,
            Description = t.Description,
            Date = t.Date,
            Category = t.Category,
            IsIncome = t.IsIncome,
            IsInstallment = t.IsInstallment,
            UserId = t.UserId
        });
    }

    public async Task<TransactionResponseDto?> GetByIdAsync(Guid id)
    {
        var transaction = await _repository.GetByIdAsync(id);
        if (transaction == null) return null;

        return new TransactionResponseDto
        {
            Id = transaction.Id,
            Amount = transaction.Amount,
            Description = transaction.Description,
            Date = transaction.Date,
            Category = transaction.Category,
            IsIncome = transaction.IsIncome,
            IsInstallment = transaction.IsInstallment,
            UserId = transaction.UserId
        };
    }

    public async Task CreateAsync(CreateTransactionDto dto)
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Amount = dto.Amount,
            Description = dto.Description,
            Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
            Category = dto.Category,
            IsIncome = dto.IsIncome,
            IsInstallment = dto.IsInstallment,
            UserId = dto.UserId
        };

        await _repository.AddAsync(transaction);
    }

    public async Task UpdateAsync(Guid id, CreateTransactionDto dto)
    {
        var existingTransaction = await _repository.GetByIdAsync(id);
        if (existingTransaction == null) throw new Exception("Transaction not found");

        existingTransaction.Amount = dto.Amount;
        existingTransaction.Description = dto.Description;
        existingTransaction.Date = dto.Date;
        existingTransaction.Category = dto.Category;
        existingTransaction.IsIncome = dto.IsIncome;
        existingTransaction.IsInstallment = dto.IsInstallment;

        await _repository.UpdateAsync(existingTransaction);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}