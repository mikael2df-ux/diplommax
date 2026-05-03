using FinanceManager.Data;
using FinanceManager.Models;
using FinanceManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Controllers;

[Authorize]
public class ReportsController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    ReportService reportService,
    ExportService exportService) : Controller
{
    public async Task<IActionResult> Index(DateOnly? startDate, DateOnly? endDate, Guid? categoryId, Guid? accountId, TransactionType? type)
    {
        await FillFiltersAsync(categoryId, accountId);
        var model = await reportService.GetReportAsync(userManager.GetUserId(User)!, startDate, endDate, categoryId, accountId, type);
        return View(model);
    }

    public async Task<IActionResult> ExportCsv(DateOnly startDate, DateOnly endDate, Guid? categoryId, Guid? accountId, TransactionType? type)
    {
        var transactions = await reportService
            .BuildQuery(userManager.GetUserId(User)!, startDate, endDate, categoryId, accountId, type)
            .OrderBy(x => x.Date)
            .ToListAsync();

        return File(exportService.ToCsv(transactions), "text/csv", $"finance-report-{DateTime.Today:yyyyMMdd}.csv");
    }

    public async Task<IActionResult> ExportExcel(DateOnly startDate, DateOnly endDate, Guid? categoryId, Guid? accountId, TransactionType? type)
    {
        var transactions = await reportService
            .BuildQuery(userManager.GetUserId(User)!, startDate, endDate, categoryId, accountId, type)
            .OrderBy(x => x.Date)
            .ToListAsync();

        return File(exportService.ToExcel(transactions), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"finance-report-{DateTime.Today:yyyyMMdd}.xlsx");
    }

    private async Task FillFiltersAsync(Guid? categoryId = null, Guid? accountId = null)
    {
        var userId = userManager.GetUserId(User)!;
        ViewBag.CategoryId = new SelectList(await context.Categories
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Name)
            .ToListAsync(), "Id", "Name", categoryId);

        ViewBag.AccountId = new SelectList(await context.Accounts
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Name)
            .ToListAsync(), "Id", "Name", accountId);
    }
}
