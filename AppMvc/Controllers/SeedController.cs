using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AppMvc.ViewModels;
using Services;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class SeedController : Controller
{
    readonly ILogger<SeedController> _logger;
    readonly IAdminService _admin_service = null;

    public SeedController(IAdminService admin_service, ILogger<SeedController> logger)
    {
        _admin_service = admin_service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Seed()
    {
        var vm = new Seed() { NrOfFriends = await LoadNrOfFriendsAsync() };
        return View("Seed", vm);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Seed(Seed vm)
    {
        if (ModelState.IsValid)
        {
            //seeds are removed either way because of the implementation av seedasync in admindbrepos.
            //letf it as is due to the projects instructions not to touch the existing code stack
            if (vm.RemoveSeeds)
            {
                await _admin_service.RemoveSeedAsync(true);
                await _admin_service.RemoveSeedAsync(false);
            }

            await _admin_service.SeedAsync(vm.NrOfItemsToSeed);
            return RedirectToAction("DataOverview", "Home");
        }

        vm.NrOfFriends = await LoadNrOfFriendsAsync();
        return View(vm);
    }

    private async Task<int> LoadNrOfFriendsAsync()
    {
        var info = await _admin_service.GuestInfoAsync();
        return info.Item.Db.NrSeededFriends + info.Item.Db.NrUnseededFriends;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new Error { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

