
using Ecommerce.Model;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Data
{
    public class EcommerceDataContext:DbContext
    {
        public EcommerceDataContext(DbContextOptions options):base(options) {
        }

        //create tables for user, role and user table 
        public DbSet<User> Users { get; set; }
        
        public DbSet<Role> Roles { get; set; }
       
        public DbSet<UserRole> userRoles { get; set; }


        // in this we are using ORM(object relational mapping) to add join query like database 
        
        // relationShip between user role and 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            //haskey => mean primary key 
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            // relation one to many 
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId);// add forgin key -
        }




    }
    }
     

