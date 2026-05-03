using FinanceManager.Data;
using FinanceManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Controllers;

[Authorize]
public class BudgetsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;
        var budgets = await context.Budgets
            .AsNoTracking()
            .Include(x => x.Category)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.StartDate)
            .ToListAsync();

        var expenseTransactions = await context.Transactions
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Type == TransactionType.Expense)
            .Select(x => new { x.CategoryId, x.Date, x.Amount })
            .ToListAsync();

        var spent = budgets.ToDictionary(
            budget => budget.Id,
            budget => expenseTransactions
                .Where(x => x.CategoryId == budget.CategoryId && x.Date >= budget.StartDate && x.Date <= budget.EndDate)
                .Sum(x => x.Amount));

        ViewBag.Spent = spent;
        return View(budgets);
    }

    public async Task<IActionResult> Create()
    {
        await FillCategoriesAsync();
        return View(new Budget());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Period,StartDate,EndDate,LimitAmount,CategoryId")] Budget budget)
    {
        budget.UserId = userManager.GetUserId(User)!;
        if (!await context.Categories.AnyAsync(x => x.Id == budget.CategoryId && x.UserId == budget.UserId && x.Type == CategoryType.Expense))
        {
            ModelState.AddModelError(nameof(Budget.CategoryId), "Выберите расходную категорию.");
        }

        if (!ModelState.IsValid)
        {
            await FillCategoriesAsync(budget.CategoryId);
            return View(budget);
        }

        context.Budgets.Add(budget);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var budget = await FindOwnedBudgetAsync(id);
        if (budget == null)
        {
            return NotFound();
        }

        await FillCategoriesAsync(budget.CategoryId);
        return View(budget);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Period,StartDate,EndDate,LimitAmount,CategoryId")] Budget budget)
    {
        if (id != budget.Id)
        {
            return BadRequest();
        }

        var existing = await FindOwnedBudgetAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        if (!await context.Categories.AnyAsync(x => x.Id == budget.CategoryId && x.UserId == existing.UserId && x.Type == CategoryType.Expense))
        {
            ModelState.AddModelError(nameof(Budget.CategoryId), "Выберите расходную категорию.");
        }

        if (!ModelState.IsValid)
        {
            await FillCategoriesAsync(budget.CategoryId);
            return View(budget);
        }

        existing.Name = budget.Name;
        existing.Period = budget.Period;
        existing.StartDate = budget.StartDate;
        existing.EndDate = budget.EndDate;
        existing.LimitAmount = budget.LimitAmount;
        existing.CategoryId = budget.CategoryId;
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var budget = await context.Budgets
            .AsNoTracking()
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userManager.GetUserId(User));

        return budget == null ? NotFound() : View(budget);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var budget = await FindOwnedBudgetAsync(id);
        if (budget == null)
        {
            return NotFound();
        }

        context.Budgets.Remove(budget);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private Task<Budget?> FindOwnedBudgetAsync(Guid id)
    {
        var userId = userManager.GetUserId(User)!;
        return context.Budgets.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
    }

    private async Task FillCategoriesAsync(Guid? selectedId = null)
    {
        var userId = userManager.GetUserId(User)!;
        ViewBag.CategoryId = new SelectList(await context.Categories
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Type == CategoryType.Expense)
            .OrderBy(x => x.Name)
            .ToListAsync(), "Id", "Name", selectedId);
    }
}
