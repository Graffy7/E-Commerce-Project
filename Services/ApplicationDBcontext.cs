using BestStoreMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BestStoreMVC.Services
{
    public class ApplicationDBcontext : IdentityDbContext<ApplicationUser>
    {

        public ApplicationDBcontext(DbContextOptions options) : base(options)
        {



        }
        public DbSet<Product> products { get; set; }
        public DbSet<Order> orders { get; set; } 
    }
}

