using FebBatch2026DotNetCoreEntityApp.Data;
using FebBatch2026DotNetCoreEntityApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FebBatch2026DotNetCoreEntityApp.Service
{
    public class SPEmpService
    {
        ApplicationDbContext db;


        public SPEmpService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public void AddEmp(Employee e)
        {
            db.Database.ExecuteSqlRaw($"exec sp_SaveEmp '{e.ename},{e.esalary},{e.mid}'");
        }

        public List<EmpDTO> FetchEmp()
        {
            var data = db.empdto.FromSqlRaw("exec sp_FetchEmp").ToList();
            return data;
        }
    }
}
