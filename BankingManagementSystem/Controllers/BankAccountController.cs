using BankingManagementSystem.Data;
using BankingManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingManagementSystem.Controllers
{
    [Authorize]
    public class BankAccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BankAccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BankAccount
        public async Task<IActionResult> Index()
        {
            var accounts = await _context.BankAccounts
                .Include(x => x.Customer)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return View(accounts);
        }

        // GET: BankAccount/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var account = await _context.BankAccounts
                .Include(x => x.Customer)
                .Include(x => x.Transactions)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (account == null)
                return NotFound();

            return View(account);
        }

        // GET: BankAccount/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = await _context.Customers
                .OrderBy(x => x.FullName)
                .ToListAsync();

            return View();
        }

        // POST: BankAccount/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            BankAccount account,
            decimal OpeningBalance)
        {
            if (OpeningBalance < 0)
            {
                ModelState.AddModelError(
                    "OpeningBalance",
                    "Opening balance cannot be negative.");
            }

            if (await _context.BankAccounts
                .AnyAsync(x => x.AccountNumber == account.AccountNumber))
            {
                ModelState.AddModelError(
                    "AccountNumber",
                    "Account number already exists.");
            }

            if (!await _context.Customers
                .AnyAsync(x => x.Id == account.CustomerId))
            {
                ModelState.AddModelError(
                    "CustomerId",
                    "Selected customer does not exist.");
            }

            if (ModelState.IsValid)
            {
                account.Balance = OpeningBalance;
                account.OpenedAt = DateTime.Now;

                _context.BankAccounts.Add(account);

                // Opening transaction
                if (OpeningBalance > 0)
                {
                    var transaction = new Transaction
                    {
                        BankAccount = account,
                        TransactionType = "Opening",
                        Amount = OpeningBalance,
                        BalanceAfterTransaction = OpeningBalance,
                        TransactionDate = DateTime.Now,
                        Description = "Initial account opening balance"
                    };

                    _context.Transactions.Add(transaction);
                }

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Bank account created successfully.";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Customers = await _context.Customers
                .OrderBy(x => x.FullName)
                .ToListAsync();

            return View(account);
        }

        // GET: BankAccount/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var account = await _context.BankAccounts
                .FindAsync(id);

            if (account == null)
                return NotFound();

            ViewBag.Customers = await _context.Customers
                .OrderBy(x => x.FullName)
                .ToListAsync();

            return View(account);
        }

        // POST: BankAccount/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            BankAccount account)
        {
            if (id != account.Id)
                return NotFound();

            var existingAccount = await _context.BankAccounts
                .FindAsync(id);

            if (existingAccount == null)
                return NotFound();

            var duplicate = await _context.BankAccounts
                .AnyAsync(x =>
                    x.AccountNumber == account.AccountNumber &&
                    x.Id != id);

            if (duplicate)
            {
                ModelState.AddModelError(
                    "AccountNumber",
                    "Account number already exists.");
            }

            if (ModelState.IsValid)
            {
                existingAccount.AccountNumber =
                    account.AccountNumber;

                existingAccount.AccountType =
                    account.AccountType;

                existingAccount.CustomerId =
                    account.CustomerId;

                // Balance is intentionally NOT edited here.
                // Balance should only change through
                // Deposit/Withdraw operations.

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Bank account updated successfully.";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Customers = await _context.Customers
                .OrderBy(x => x.FullName)
                .ToListAsync();

            return View(account);
        }

        // GET: BankAccount/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var account = await _context.BankAccounts
                .Include(x => x.Customer)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (account == null)
                return NotFound();

            return View(account);
        }

        // POST: BankAccount/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var account = await _context.BankAccounts
                .Include(x => x.Transactions)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (account == null)
                return NotFound();

            if (account.Balance > 0)
            {
                TempData["Error"] =
                    "Account cannot be deleted while balance is greater than zero.";

                return RedirectToAction(nameof(Index));
            }

            _context.Transactions.RemoveRange(
                account.Transactions);

            _context.BankAccounts.Remove(account);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Bank account deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}