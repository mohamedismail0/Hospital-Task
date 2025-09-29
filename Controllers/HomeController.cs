using System.Diagnostics;
using DoctorManagementSystem.DataAccess;
using DoctorManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoctorManagementSystem.Controllers
{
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

        public IActionResult Privacy()
        {
            return View();
        }

        //public ViewResult ReservationsManagement()
        //{
        //    return View();
        //}
        //public ViewResult CompleteAppointment()
        //{
        //    return View();
        //}
        //public ViewResult BookAppointment()
        //{
        //    return View();
        //}

        

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
