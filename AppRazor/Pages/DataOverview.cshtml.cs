using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Models.Interfaces;
using Services.Interfaces;
namespace AppRazor.Pages;

public record CountryCount(string Country, int Count);
public class DataOverviewModel : PageModel
{
    public GstUsrInfoAllDto Info {get; set;}
    public List<CountryCount> CountryCounts {get; set;}
    readonly ILogger<DataOverviewModel> _logger;
    readonly IAdminService _service = null;
    readonly IFriendsService _friendService = null;

    public async Task<IActionResult> OnGetAsync()
    {
        Info = (await _service.GuestInfoAsync()).Item;
        CountryCounts = await CountryCountAsync();
        return Page();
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

    public DataOverviewModel(ILogger<DataOverviewModel> logger, IAdminService service, IFriendsService friendService)
    {
        _logger = logger;
        _service = service;
        _friendService = friendService;
    }
}