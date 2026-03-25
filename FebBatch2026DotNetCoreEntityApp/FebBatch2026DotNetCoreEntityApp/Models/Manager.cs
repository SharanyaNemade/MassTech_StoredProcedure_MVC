using System.ComponentModel.DataAnnotations;

namespace FebBatch2026DotNetCoreEntityApp.Models
{
    public class Manager
    {
        [Key]
        public int mid { get; set; }
        public string mname { get; set; }
        public List<Employee> emps { get; set; }
    }
}
