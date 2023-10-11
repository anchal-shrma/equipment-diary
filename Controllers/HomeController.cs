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

    // Retrieving the list of equipments 
    public IActionResult AllEquipment()
    {
        {
            var list = EquipmentRepository.GetAllEquips();
            return View(list);      
        }
    }

    // Retrieving all the available equipments
    public IActionResult AvailableEquipment()
    {
        var availableEquips = EquipmentRepository.GetAvailableEquipments();
        return View("AllEquipment", availableEquips);
    }

    // Requesting the equipments
    public IActionResult RequestForm()
    {  
        return View();
    }

    [HttpPost]
    public IActionResult SaveRequest(Request request){

        //server side validation
        if(ModelState.IsValid){
            //save request
            RequestRepository.AddRequest(request);
            return View("Confirmation"); 
        }
        else
        {
            return View("RequestForm", request); 
        }

    }

    // Getting all the requests made by user
    public IActionResult Requests(){
        var list = RequestRepository.GetAllRequests();
        return View("Requests",list);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
