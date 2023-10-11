using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Assignment1.Models;
using Microsoft.AspNetCore.Identity;
namespace Assignment1.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult AllEquipment()
    {
        // Retrieve the list of equipment from your data source
        {
            var list = EquipmentRepository.GetAllItems();
            return View(list);      
        }
    }

    public IActionResult AvailableEquipment()
    {
        var availableEquips = EquipmentRepository.GetAvailableEquipments();
            // return View("AvailableEquipment", availableEquips);
        return View("AllEquipment", availableEquips);
    }

    public IActionResult RequestForm()
    {
    // var model = new GuestRequest();
    // return View(model);    
    return View();
    }

    [HttpPost]
    public IActionResult SaveRequest(GuestRequest request){

        //todo: server side validation
        if(ModelState.IsValid){

            //todo: save response
            Repository.AddRequest(request);

            //todo: show thanks page
            return View("Confirmation"); // Assuming "Thanks" is the name of your "Thanks" view
        }
        else
        {
            // If the request is invalid, return to the form with error messages
            return View("RequestForm", request); // Redirect back to the form with validation errors
        }
        //     return View("Your reuest has been successful!!! Someone will be in touch with you soon...", request);
        //     // return Content($"Thank you {response.Name}");
        // }
        // else{
        //     return View("Error is being displayed", request);
        // }

    }

    // // /api/todoitems/complete
    //     [HttpGet("AvailableEquipment")]
    //     public IActionResult GetAvailableEquipments(){
    //         var availableEquips = EquipmentRepository.GetAvailableEquipments();
    //         return View("AvailableEquipment", availableEquips);
    //     }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
