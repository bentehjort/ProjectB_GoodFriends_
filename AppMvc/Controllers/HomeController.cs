using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AppMvc.ViewModels;
using Services;
using Microsoft.VisualBasic;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class HomeController : Controller
{
    readonly ILogger<HomeController> _logger;
    readonly IAdminService _service = null;
    readonly IFriendsService _friendService = null;

    public HomeController(ILogger<HomeController> logger, IAdminService service, IFriendsService friendService)
    {
        _logger = logger;
        _service = service;
        _friendService = friendService;
    }

    public async Task<IActionResult> Index()
    {
        return View();
    }

    public async Task<IActionResult> DataOverview()
    {
        var vm = new DataOverview(){Info = (await _service.GuestInfoAsync()).Item, CountryCounts = await CountryCountAsync()};
        return View(vm);
    }
    private async Task<List<CountryCount>> CountryCountAsync()
    {
        var first = await _friendService.ReadFriendsAsync(true, false, null, 0, 1);

        var all = await _friendService.ReadFriendsAsync(true, false, null, 0, first.DbItemsCount);

        return all.PageItems
        .GroupBy(f=> f.Address?.Country ?? "Unknown")
        .Select(c=> new CountryCount(c.Key, c.Count()))
        .OrderBy(cc=> cc.Country)
        .ToList();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new Error { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

