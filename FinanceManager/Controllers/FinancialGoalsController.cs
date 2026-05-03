using FinanceManager.Data;
using FinanceManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Controllers;

[Authorize]
public class FinancialGoalsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;
        return View(await context.FinancialGoals
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Status)
            .ThenBy(x => x.Deadline)
            .ToListAsync());
    }

    public IActionResult Create()
    {
        return View(new FinancialGoal());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,TargetAmount,CurrentAmount,Deadline,Description,Status")] FinancialGoal goal)
    {
        goal.UserId = userManager.GetUserId(User)!;
        if (!ModelState.IsValid)
        {
            return View(goal);
        }

        if (goal.CurrentAmount >= goal.TargetAmount)
        {
            goal.Status = GoalStatus.Completed;
        }

        context.FinancialGoals.Add(goal);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var goal = await FindOwnedGoalAsync(id);
        return goal == null ? NotFound() : View(goal);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,TargetAmount,CurrentAmount,Deadline,Description,Status")] FinancialGoal goal)
    {
        if (id != goal.Id)
        {
            return BadRequest();
        }

        var existing = await FindOwnedGoalAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(goal);
        }

        existing.Name = goal.Name;
        existing.TargetAmount = goal.TargetAmount;
        existing.CurrentAmount = goal.CurrentAmount;
        existing.Deadline = goal.Deadline;
        existing.Description = goal.Description;
        existing.Status = goal.CurrentAmount >= goal.TargetAmount ? GoalStatus.Completed : goal.Status;
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var goal = await FindOwnedGoalAsync(id);
        return goal == null ? NotFound() : View(goal);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var goal = await FindOwnedGoalAsync(id);
        if (goal == null)
        {
            return NotFound();
        }

        context.FinancialGoals.Remove(goal);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private Task<FinancialGoal?> FindOwnedGoalAsync(Guid id)
    {
        var userId = userManager.GetUserId(User)!;
        return context.FinancialGoals.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
    }
}
