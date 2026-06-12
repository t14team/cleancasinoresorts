using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FinlandCasinoHotels.Models;

namespace FinlandCasinoHotels.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index(string? gclid, string? gbraid)
    {
        // string googleId = "";

        // if (!string.IsNullOrEmpty(gclid))
        // {
        //     googleId = gclid;
        // }
        // else if (string.IsNullOrEmpty(gclid))
        // {
        //     if (!string.IsNullOrEmpty(gbraid))
        //     {
        //         googleId = gclid;
        //     }
        // }

        // if (!string.IsNullOrEmpty(googleId))
        // {

        //     var (res, userId) = await UrilisResult.Check(
        //                   Request,
        //                   "poland",
        //                   "t14pl406|pl1|t14",
        //                   googleId);


        //     if (res)
        //     {
        //         ViewBag.userId = userId;
        //         return View("Indexv2");
        //     }
        // }


        var hotels = new List<HotelCard>
        {
            new()
            {
                Name = "Atlantic Shore Resort & Casino",
                Location = "Atlantic City, New Jersey",
                Description = "A well-maintained beachfront property with bright gaming floors, comfortable rooms, and clear signage throughout. Daily housekeeping and on-site dining keep every visit straightforward and pleasant.",
                ImageUrl = "/images/resort-1.jpg",
                Amenities = ["Ocean Views", "Table Games", "Pool", "On-site Dining"]
            },
            new()
            {
                Name = "Desert Palm Casino Hotel",
                Location = "Las Vegas, Nevada",
                Description = "A mid-strip hotel focused on cleanliness and guest comfort. Updated rooms, a tidy casino floor, and helpful staff make it easy to relax between shows and dining on the Strip.",
                ImageUrl = "/images/resort-2.jpg",
                Amenities = ["Updated Rooms", "Slot Floor", "Fitness Center", "Concierge"]
            },
            new()
            {
                Name = "Lakeview Casino Lodge",
                Location = "Lake Tahoe, California",
                Description = "A quiet resort beside the lake with fresh interiors and well-kept common areas. Ideal for guests who want gaming, nature, and a calm atmosphere without excess noise or clutter.",
                ImageUrl = "/images/resort-3.jpg",
                Amenities = ["Lake Access", "Poker Room", "Spa", "Family Suites"]
            },
            new()
            {
                Name = "Gulf Coast Casino Inn",
                Location = "Biloxi, Mississippi",
                Description = "A practical Gulf Coast stay with spotless rooms, organized casino operations, and friendly service. Close to the waterfront with easy parking and simple check-in.",
                ImageUrl = "/images/resort-4.jpg",
                Amenities = ["Waterfront", "Blackjack", "Free Parking", "Breakfast"]
            }
        };

        return View(hotels);
    }

    public IActionResult About()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View(new ContactViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(ContactViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _logger.LogInformation(
            "Contact form submitted by {Name} ({Email}): {Subject}",
            model.Name, model.Email, model.Subject);

        TempData["Success"] = true;
        return RedirectToAction(nameof(Contact));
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
