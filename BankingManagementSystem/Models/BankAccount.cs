using System.ComponentModel.DataAnnotations;

namespace BankingManagementSystem.Models
{
    public class BankAccount
    {
        public int Id { get; set; }

        [Required]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        public string AccountType { get; set; } = "Savings";

        public decimal Balance { get; set; }

        public DateTime OpenedAt { get; set; } = DateTime.Now;

        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        public ICollection<Transaction> Transactions { get; set; }
            = new List<Transaction>();
    }
}