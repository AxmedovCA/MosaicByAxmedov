using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MosaicByAxmedov.Models;

namespace MosaicByAxmedov.Controllers
{
    public class TeamController : Controller
    {
       

        public IActionResult Index()
        {
            return View();
        }

       
    }
}
