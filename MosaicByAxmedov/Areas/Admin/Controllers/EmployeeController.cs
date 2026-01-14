using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MosaicByAxmedov.Context;
using MosaicByAxmedov.Helpers;
using MosaicByAxmedov.Models;
using MosaicByAxmedov.ViewModels.EmployeeViewModel;

namespace MosaicByAxmedov.Areas.Admin.Controllers
{
	[Area("Admin")]
	public class EmployeeController : Controller
	{
		private readonly string folderPath;
		private readonly AppDbContext _context;
		private readonly IWebHostEnvironment _environment;
		public EmployeeController(AppDbContext context, IWebHostEnvironment environment)
		{
			_context = context;
			_environment = environment;
			folderPath = Path.Combine(_environment.WebRootPath, "assets", "images");
		}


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
			await SendPositionWithViewBag();
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> Create(EmployeeCreateVM vm)
		{
			await SendPositionWithViewBag();
			if (!ModelState.IsValid)
			{
				return View(vm);
			}
			var isExistPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);
			if (!isExistPosition)
			{
				ModelState.AddModelError("PositionId", "This position not found");
				return View(vm);
			}
			if (!(vm.Image?.CheckSize(2)) ?? false)
            {
				ModelState.AddModelError("Image", "Max 2 mb");
				return View(vm);
			}
			if (!(vm.Image?.CheckType("image")) ?? false)
            {
				ModelState.AddModelError("Image", "Ancaq sekil formatinda");
				return View(vm);
			}
			string uniqueFileName = await vm.Image.FileUploadAsync(folderPath);
			Employee employee = new()
			{
				Name = vm.Name,
				Description = vm.Description,
				PositionId = vm.PositionId,
				ImagePath = uniqueFileName

			};
			await _context.AddAsync(employee);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}
		public async Task<IActionResult> Delete(int id)
		{
			var employee = await _context.Employees.FindAsync(id);
            if (employee is null)
            {
				return NotFound();
            }
			_context.Employees.Remove(employee);
			await _context.SaveChangesAsync();
			string deleteFile = Path.Combine(folderPath, employee.ImagePath);
			FileHelper.DeleteFile(deleteFile);
			return RedirectToAction(nameof(Index));
        }
		public async Task<IActionResult> Update(int id)
		{
			var employee = await _context.Employees.FindAsync(id);
			if (employee is null)
			{
				return NotFound();
			}
			EmployeeUpdate vm = new EmployeeUpdate()
			{
			Id = employee.Id,
			Name = employee.Name,
			Description = employee.Description,
			PositionId = employee.PositionId,
			};
			await SendPositionWithViewBag();
			return View(vm);
		}
		[HttpPost]
		public async Task<IActionResult> Update(EmployeeUpdate vm)
		{
			await SendPositionWithViewBag();
			if (!ModelState.IsValid)
			{
				return View(vm);
			}
			var existEmployee = await _context.Employees.FindAsync(vm.Id);
			if (existEmployee is null)
			{
				return BadRequest();
			}
			var isExistPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);

			if (!isExistPosition)
			{
				ModelState.AddModelError("PositionId", "This positions not found");
				return View(vm);
			}
			if (!(vm.Image?.CheckSize(2)) ?? false)
			{
				ModelState.AddModelError("Image", "Max size image 2 mb");
			}
			if (!vm.Image?.CheckType("image") ?? false)
			{
				ModelState.AddModelError("Image", "Ancaq sekil formatinda");
				return View(vm);
			}
			existEmployee.Name = vm.Name;
			existEmployee.Description = vm.Description;
			existEmployee.PositionId = vm.PositionId;
			if (vm.Image is { })
			{
				string newImagePath = await vm.Image.FileUploadAsync(folderPath);
				string deleteImagePath = Path.Combine(folderPath, existEmployee.ImagePath);
				FileHelper.DeleteFile(deleteImagePath);
				existEmployee.ImagePath = newImagePath;
			}
			_context.Employees.Update(existEmployee);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}
		private async Task SendPositionWithViewBag()
		{
			var positions = await _context.Positions.ToListAsync();
			ViewBag.Positions = positions;
		}
	}
}
