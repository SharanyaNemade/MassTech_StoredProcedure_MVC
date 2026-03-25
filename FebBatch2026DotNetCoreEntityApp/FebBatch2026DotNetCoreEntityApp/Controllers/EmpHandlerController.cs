using FebBatch2026DotNetCoreEntityApp.Models;
using FebBatch2026DotNetCoreEntityApp.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FebBatch2026DotNetCoreEntityApp.Controllers
{
    public class EmpHandlerController : Controller
    {
        IEmpService service;
        public EmpHandlerController(IEmpService service)
        {
            this.service = service;
        }
        public IActionResult Index()
        {
            var data=service.FetchEmp();
            return View(data);
        }

        public IActionResult AddNewEmp()
        {
            var mdata=service.FetchManagers();
            ViewBag.managerdata = new SelectList(mdata, "mid","mname");
            return View();
        }
        [HttpPost]
        public IActionResult AddNewEmp(Employee e)
        {
            service.AddEmp(e);
            return RedirectToAction("Index");
        }
    }
}
