using LibraryManagementSystem.Models.Entitites;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {

        }

       
        public DbSet<AdminModel> Admins { get; set; }

    }
}
