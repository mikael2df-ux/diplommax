using FinanceManager.Data;
using FinanceManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Controllers;

[Authorize]
public class CategoriesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;
        var categories = await context.Categories
            .AsNoTracking()
            .Include(x => x.ParentCategory)
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Type)
            .ThenBy(x => x.ParentCategory!.Name)
            .ThenBy(x => x.Name)
            .ToListAsync();

        return View(categories);
    }

    public async Task<IActionResult> Create()
    {
        await FillParentCategoriesAsync();
        return View(new Category { Type = CategoryType.Expense });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Type,ParentCategoryId")] Category category)
    {
        category.UserId = userManager.GetUserId(User)!;
        if (!ModelState.IsValid)
        {
            await FillParentCategoriesAsync(category.ParentCategoryId);
            return View(category);
        }

        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var category = await FindOwnedCategoryAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        await FillParentCategoriesAsync(category.ParentCategoryId, category.Id);
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Type,ParentCategoryId")] Category category)
    {
        if (id != category.Id)
        {
            return BadRequest();
        }

        var existing = await FindOwnedCategoryAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await FillParentCategoriesAsync(category.ParentCategoryId, category.Id);
            return View(category);
        }

        existing.Name = category.Name;
        existing.Type = category.Type;
        existing.ParentCategoryId = category.ParentCategoryId == existing.Id ? null : category.ParentCategoryId;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var category = await context.Categories
            .AsNoTracking()
            .Include(x => x.ParentCategory)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userManager.GetUserId(User));

        return category == null ? NotFound() : View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var category = await context.Categories
            .Include(x => x.Transactions)
            .Include(x => x.Budgets)
            .Include(x => x.Children)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userManager.GetUserId(User));

        if (category == null)
        {
            return NotFound();
        }

        if (category.Transactions.Count > 0 || category.Budgets.Count > 0 || category.Children.Count > 0)
        {
            ModelState.AddModelError(string.Empty, "Категорию нельзя удалить: она используется в операциях, бюджетах или дочерних категориях.");
            return View("Delete", category);
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private Task<Category?> FindOwnedCategoryAsync(Guid id)
    {
        var userId = userManager.GetUserId(User)!;
        return context.Categories.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
    }

    private async Task FillParentCategoriesAsync(Guid? selectedId = null, Guid? excludeId = null)
    {
        var userId = userManager.GetUserId(User)!;
        var categories = await context.Categories
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Id != excludeId)
            .OrderBy(x => x.Type)
            .ThenBy(x => x.Name)
            .ToListAsync();

        ViewBag.ParentCategoryId = new SelectList(categories, "Id", "Name", selectedId);
    }
}
