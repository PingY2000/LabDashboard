// Data/ApplicationDbContext.cs
using LabDashboard.App.Models; // 引入你的模型命名空间
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LabDashboard.Data
{
    // 注意这里的泛型参数改为了 ApplicationUser
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // 在这里为你创建的每个模型添加 DbSet
        public DbSet<TestDevice> TestDevices { get; set; }
        public DbSet<TestRequest> TestRequests { get; set; }
    }
}