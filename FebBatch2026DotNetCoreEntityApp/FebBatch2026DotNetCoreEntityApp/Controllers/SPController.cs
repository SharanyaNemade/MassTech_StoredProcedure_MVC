using FebBatch2026DotNetCoreEntityApp.Models;
using FebBatch2026DotNetCoreEntityApp.Repository;
using Microsoft.AspNetCore.Mvc;

namespace FebBatch2026DotNetCoreEntityApp.Controllers
{
    public class SPController : Controller
    {
        ISPEmpService service;

        public SPController(ISPEmpService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            var data = service.FetchEmp();
            return View(data);
        }

        public IActionResult AddEmp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddEmp(Employee e)
        {

            service.AddEmp(e);
            TempData["success"] = "Added Success";
            return RedirectToAction("Index");

        }
    }
}
