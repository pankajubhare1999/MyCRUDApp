using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using UserProject.Model;



namespace UserProject.UserData
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) :base(options) { }

        public DbSet<UserModel> userModels { get; set; } 
    }
    
}
