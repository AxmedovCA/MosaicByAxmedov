using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MosaicByAxmedov.Context;
using MosaicByAxmedov.ViewModels.EmployeeViewModel;

namespace MosaicByAxmedov.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EmployeeController(AppDbContext _context) : Controller
    {

        
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Select(x => new EmployeeGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ImagePath = x.ImagePath,
                PositionName = x.Position.Name
            }).ToListAsync();
            return View(employees);
        }
        public async Task<IActionResult> Create()
        {
          await  SendPositionWithViewBag();
            return View();
        }

        private async Task SendPositionWithViewBag()
        {
            var positions =await _context.Positions.ToListAsync();
            ViewBag.Positions = positions;
        }
    }
}
