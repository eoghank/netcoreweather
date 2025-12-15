using Microsoft.AspNetCore.Mvc;
using WeatherMvc.Models;
using WeatherMvc.Services;

namespace WeatherMvc.Controllers;

public class HomeController : Controller
{
    private readonly OpenMeteoClient _client;
    public HomeController(OpenMeteoClient client) => _client = client;

    [HttpGet]
    public async Task<IActionResult> Index(string? city, string? unit, CancellationToken ct)
    {
        var vm = new WeatherViewModel
        {
            City = city,
            Unit = string.IsNullOrWhiteSpace(unit) ? "C" : unit!.Trim()
        };

        if (!string.IsNullOrWhiteSpace(city))
        {
            try
            {
                vm.Weather = await _client.GetWeatherByCityAsync(city, ct);
            }
            catch (Exception ex)
            {
                vm.Error = ex.Message;
            }
        }

        return View(vm);
    }

    [HttpGet]
    public IActionResult Error()
    {
        return View();
    }
}
