using System.ComponentModel.DataAnnotations;

namespace BankingManagementSystem.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        public int BankAccountId { get; set; }

        public BankAccount? BankAccount { get; set; }

        [Required]
        public string TransactionType { get; set; } = string.Empty;

        [Range(1, 100000000)]
        public decimal Amount { get; set; }

        public decimal BalanceAfterTransaction { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public string? Description { get; set; }
    }
}