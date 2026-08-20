using BankingManagementSystem.Data;
using BankingManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingManagementSystem.Controllers
{
    [Authorize]
    public class TransactionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransactionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Transaction
        public async Task<IActionResult> Index()
        {
            var transactions = await _context.Transactions
                .Include(x => x.BankAccount)
                .ThenInclude(x => x!.Customer)
                .OrderByDescending(x => x.TransactionDate)
                .ToListAsync();

            return View(transactions);
        }

        // GET: Transaction/Deposit/5
        public async Task<IActionResult> Deposit(int? accountId)
        {
            if (accountId == null)
                return NotFound();

            var account = await _context.BankAccounts
                .Include(x => x.Customer)
                .FirstOrDefaultAsync(x => x.Id == accountId);

            if (account == null)
                return NotFound();

            ViewBag.Account = account;

            return View();
        }

        // POST: Transaction/Deposit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deposit(
            int accountId,
            decimal amount,
            string? description)
        {
            if (amount <= 0)
            {
                ModelState.AddModelError(
                    "amount",
                    "Deposit amount must be greater than zero.");
            }

            var account = await _context.BankAccounts
                .FirstOrDefaultAsync(x => x.Id == accountId);

            if (account == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Account = account;
                return View();
            }

            // Update balance
            account.Balance += amount;

            // Create transaction
            var transaction = new Transaction
            {
                BankAccountId = account.Id,
                TransactionType = "Deposit",
                Amount = amount,
                BalanceAfterTransaction = account.Balance,
                TransactionDate = DateTime.Now,
                Description = string.IsNullOrWhiteSpace(description)
                    ? "Cash deposit"
                    : description
            };

            _context.Transactions.Add(transaction);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"₹{amount:N2} deposited successfully.";

            return RedirectToAction(
                "Details",
                "BankAccount",
                new { id = account.Id });
        }

        // GET: Transaction/Withdraw/5
        public async Task<IActionResult> Withdraw(int? accountId)
        {
            if (accountId == null)
                return NotFound();

            var account = await _context.BankAccounts
                .Include(x => x.Customer)
                .FirstOrDefaultAsync(x => x.Id == accountId);

            if (account == null)
                return NotFound();

            ViewBag.Account = account;

            return View();
        }

        // POST: Transaction/Withdraw
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(
            int accountId,
            decimal amount,
            string? description)
        {
            var account = await _context.BankAccounts
                .FirstOrDefaultAsync(x => x.Id == accountId);

            if (account == null)
                return NotFound();

            if (amount <= 0)
            {
                ModelState.AddModelError(
                    "amount",
                    "Withdrawal amount must be greater than zero.");
            }

            // Insufficient balance check
            if (amount > account.Balance)
            {
                ModelState.AddModelError(
                    "amount",
                    "Insufficient balance.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Account = account;
                return View();
            }

            // Update balance
            account.Balance -= amount;

            // Create transaction
            var transaction = new Transaction
            {
                BankAccountId = account.Id,
                TransactionType = "Withdraw",
                Amount = amount,
                BalanceAfterTransaction = account.Balance,
                TransactionDate = DateTime.Now,
                Description = string.IsNullOrWhiteSpace(description)
                    ? "Cash withdrawal"
                    : description
            };

            _context.Transactions.Add(transaction);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"₹{amount:N2} withdrawn successfully.";

            return RedirectToAction(
                "Details",
                "BankAccount",
                new { id = account.Id });
        }

        // GET: Transaction/History/5
        public async Task<IActionResult> History(int? accountId)
        {
            if (accountId == null)
                return NotFound();

            var account = await _context.BankAccounts
                .Include(x => x.Customer)
                .FirstOrDefaultAsync(x => x.Id == accountId);

            if (account == null)
                return NotFound();

            var transactions = await _context.Transactions
                .Where(x => x.BankAccountId == accountId)
                .OrderByDescending(x => x.TransactionDate)
                .ToListAsync();

            ViewBag.Account = account;

            return View(transactions);
        }
    }
}