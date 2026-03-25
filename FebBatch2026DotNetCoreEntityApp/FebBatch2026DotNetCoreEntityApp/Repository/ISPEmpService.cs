using FebBatch2026DotNetCoreEntityApp.Models;

namespace FebBatch2026DotNetCoreEntityApp.Repository
{
    public interface ISPEmpService
    {
        void AddEmp(Employee e);
        string? FetchEmp();
    }
}
