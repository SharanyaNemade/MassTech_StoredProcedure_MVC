using FebBatch2026DotNetCoreEntityApp.Models;

namespace FebBatch2026DotNetCoreEntityApp.Repository
{
    public interface IEmpService
    {
        void AddEmp(Employee e);
        List<Employee> FetchEmp();
        List<Manager> FetchManagers();

        void DelEmp(int id);
        void AddManager(Manager m);
    }
}
