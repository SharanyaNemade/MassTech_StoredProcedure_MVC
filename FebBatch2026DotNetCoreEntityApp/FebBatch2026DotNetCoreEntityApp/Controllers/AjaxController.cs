using FebBatch2026DotNetCoreEntityApp.Models;
using FebBatch2026DotNetCoreEntityApp.Repository;
using Microsoft.AspNetCore.Mvc;

namespace FebBatch2026DotNetCoreEntityApp.Controllers
{
    public class AjaxController : Controller
    {
        IEmpService service;

        public AjaxController(IEmpService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddManager(Manager m)
        {
            service.AddManager(m);
            return Json("");
        }


        public IActionResult FetchManager()
        {
            var data = service.FetchManagers();
            return Json(data);
        }
    }
}
