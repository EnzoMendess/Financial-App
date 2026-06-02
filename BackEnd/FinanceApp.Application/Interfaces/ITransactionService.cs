using FinanceApp.Application.DTOs;

namespace FinanceApp.Application.Interfaces;

public interface ITransactionService
{
    Task<IEnumerable<TransactionResponseDto>> GetAllByUserIdAsync(Guid userId);
    Task<TransactionResponseDto?> GetByIdAsync(Guid id);
    Task CreateAsync(CreateTransactionDto dto);
    Task UpdateAsync(Guid id, CreateTransactionDto dto);
    Task DeleteAsync(Guid id);
}