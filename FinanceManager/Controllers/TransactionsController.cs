using FinanceManager.Data;
using FinanceManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Controllers;

[Authorize]
public class TransactionsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index(DateOnly? startDate, DateOnly? endDate, Guid? categoryId, Guid? accountId, string? search)
    {
        var userId = userManager.GetUserId(User)!;
        var query = context.Transactions
            .AsNoTracking()
            .Include(x => x.Account)
            .Include(x => x.Category)
            .Include(x => x.Tags)
            .Where(x => x.UserId == userId);

        if (startDate.HasValue)
        {
            query = query.Where(x => x.Date >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(x => x.Date <= endDate.Value);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        if (accountId.HasValue)
        {
            query = query.Where(x => x.AccountId == accountId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => (x.Description ?? string.Empty).Contains(search) || x.Tags.Any(t => t.Name.Contains(search)));
        }

        await FillSelectListsAsync(categoryId, accountId);
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
        ViewBag.Search = search;

        return View(await query
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await FillSelectListsAsync();
        return View(new FinancialTransaction { Type = TransactionType.Expense, Date = DateOnly.FromDateTime(DateTime.Today) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Type,Amount,Date,Description,Notes,TagList,AccountId,CategoryId")] FinancialTransaction transaction)
    {
        transaction.UserId = userManager.GetUserId(User)!;
        if (!await ValidateOwnedReferencesAsync(transaction))
        {
            ModelState.AddModelError(string.Empty, "Выберите существующие счёт и категорию.");
        }

        if (!ModelState.IsValid)
        {
            await FillSelectListsAsync(transaction.CategoryId, transaction.AccountId);
            return View(transaction);
        }

        await ApplyBalanceAsync(transaction.AccountId, transaction.Type, transaction.Amount, 1);
        await ApplyTagsAsync(transaction, transaction.TagList);
        context.Transactions.Add(transaction);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var transaction = await context.Transactions
            .Include(x => x.Tags)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userManager.GetUserId(User));

        if (transaction == null)
        {
            return NotFound();
        }

        transaction.TagList = string.Join(", ", transaction.Tags.Select(x => x.Name));
        await FillSelectListsAsync(transaction.CategoryId, transaction.AccountId);
        return View(transaction);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, [Bind("Id,Type,Amount,Date,Description,Notes,TagList,AccountId,CategoryId")] FinancialTransaction transaction)
    {
        if (id != transaction.Id)
        {
            return BadRequest();
        }

        var existing = await context.Transactions
            .Include(x => x.Tags)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userManager.GetUserId(User));

        if (existing == null)
        {
            return NotFound();
        }

        transaction.UserId = existing.UserId;
        if (!await ValidateOwnedReferencesAsync(transaction))
        {
            ModelState.AddModelError(string.Empty, "Выберите существующие счёт и категорию.");
        }

        if (!ModelState.IsValid)
        {
            await FillSelectListsAsync(transaction.CategoryId, transaction.AccountId);
            return View(transaction);
        }

        await ApplyBalanceAsync(existing.AccountId, existing.Type, existing.Amount, -1);
        await ApplyBalanceAsync(transaction.AccountId, transaction.Type, transaction.Amount, 1);

        existing.Type = transaction.Type;
        existing.Amount = transaction.Amount;
        existing.Date = transaction.Date;
        existing.Description = transaction.Description;
        existing.Notes = transaction.Notes;
        existing.AccountId = transaction.AccountId;
        existing.CategoryId = transaction.CategoryId;
        await ApplyTagsAsync(existing, transaction.TagList);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var transaction = await context.Transactions
            .AsNoTracking()
            .Include(x => x.Account)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userManager.GetUserId(User));

        return transaction == null ? NotFound() : View(transaction);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var transaction = await context.Transactions
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userManager.GetUserId(User));

        if (transaction == null)
        {
            return NotFound();
        }

        await ApplyBalanceAsync(transaction.AccountId, transaction.Type, transaction.Amount, -1);
        context.Transactions.Remove(transaction);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task FillSelectListsAsync(Guid? categoryId = null, Guid? accountId = null)
    {
        var userId = userManager.GetUserId(User)!;
        ViewBag.AccountId = new SelectList(await context.Accounts
            .AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsArchived)
            .OrderBy(x => x.Name)
            .ToListAsync(), "Id", "Name", accountId);

        ViewBag.CategoryId = new SelectList(await context.Categories
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Type)
            .ThenBy(x => x.Name)
            .ToListAsync(), "Id", "Name", categoryId);
    }

    private async Task<bool> ValidateOwnedReferencesAsync(FinancialTransaction transaction)
    {
        var userId = userManager.GetUserId(User)!;
        var category = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == transaction.CategoryId && x.UserId == userId);

        if (category == null)
        {
            return false;
        }

        var categoryMatchesType = transaction.Type == TransactionType.Income
            ? category.Type == CategoryType.Income
            : category.Type == CategoryType.Expense;

        return categoryMatchesType
            && await context.Accounts.AnyAsync(x => x.Id == transaction.AccountId && x.UserId == userId);
    }

    private async Task ApplyBalanceAsync(Guid accountId, TransactionType type, decimal amount, int direction)
    {
        var account = await context.Accounts.FirstAsync(x => x.Id == accountId && x.UserId == userManager.GetUserId(User));
        var signedAmount = type == TransactionType.Income ? amount : -amount;
        account.CurrentBalance += signedAmount * direction;
    }

    private async Task ApplyTagsAsync(FinancialTransaction transaction, string? tagList)
    {
        transaction.Tags.Clear();
        var names = (tagList ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(10)
            .ToList();

        if (names.Count == 0)
        {
            return;
        }

        var userId = userManager.GetUserId(User)!;
        var existingTags = await context.Tags
            .Where(x => x.UserId == userId && names.Contains(x.Name))
            .ToListAsync();

        foreach (var name in names)
        {
            var tag = existingTags.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
            if (tag == null)
            {
                tag = new Tag { Name = name, UserId = userId };
                context.Tags.Add(tag);
            }

            transaction.Tags.Add(tag);
        }
    }
}
