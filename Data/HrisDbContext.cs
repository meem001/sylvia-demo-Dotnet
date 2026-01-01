using Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo.Data
{
    public class HrisDbContext : DbContext
    {
        public HrisDbContext(DbContextOptions<HrisDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<PayrollHead> PayrollHeads { get; set; }
        public DbSet<GradePayrollConfig> GradePayrollConfigs { get; set; }
        public DbSet<EmployeePayrollConfig> EmployeePayrollConfigs { get; set; }
        public DbSet<PayrollResult> PayrollResults { get; set; }
        public DbSet<PayrollResultItem> PayrollResultItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // এখানে future এ fluent configuration দিতে পারবেন
        }
    }
}
