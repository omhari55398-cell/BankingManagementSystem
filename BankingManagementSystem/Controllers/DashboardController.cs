using BankingManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingManagementSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalCustomers = _context.Customers.Count();
            ViewBag.TotalAccounts = _context.BankAccounts.Count();

            ViewBag.TotalBalance = _context.BankAccounts
                .Sum(x => (decimal?)x.Balance) ?? 0;

            ViewBag.TotalTransactions = _context.Transactions.Count();

            return View();
        }
    }
}