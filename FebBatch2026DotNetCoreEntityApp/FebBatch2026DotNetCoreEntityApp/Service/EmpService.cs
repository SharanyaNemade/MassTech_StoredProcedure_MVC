using FebBatch2026DotNetCoreEntityApp.Data;
using FebBatch2026DotNetCoreEntityApp.Models;
using FebBatch2026DotNetCoreEntityApp.Repository;
using Microsoft.EntityFrameworkCore;

namespace FebBatch2026DotNetCoreEntityApp.Service
{
    public class EmpService : IEmpService
    {
        ApplicationDbContext db;
        public EmpService(ApplicationDbContext db)
        {
            this.db = db;
        }
        public void AddEmp(Employee e)
        {
            db.emps.Add(e);
            db.SaveChanges();
        }

        

        public List<Employee> FetchEmp()
        {
            var data=db.emps.Include(x=>x.managers).ToList();
            return data;
        }

        public List<Manager> FetchManagers()
        {
            var data = db.managers.ToList();
            return data;
        }



        public void AddManager(Manager m)
        {
            db.managers.Add(m);
            db.SaveChanges();
        }

        public void DelEmp(int id)
        {
            var obj = db.emps.Find(id);
            db.emps.Remove(obj);
            db.SaveChanges();
        }
    }
}
