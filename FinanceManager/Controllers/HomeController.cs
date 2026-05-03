using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FinanceManager.Models;
using FinanceManager.Services;
using Microsoft.AspNetCore.Identity;

namespace FinanceManager.Controllers;

public class HomeController(DashboardService dashboardService, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return View();
        }

        var model = await dashboardService.GetDashboardAsync(userManager.GetUserId(User)!);
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
