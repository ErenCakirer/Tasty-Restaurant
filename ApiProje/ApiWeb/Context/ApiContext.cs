using ApiWeb.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiWeb.Context
{
    public class ApiContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;initial catalog=TastyDb;integrated security=true");
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Chef> Chefs  { get; set; }
        public DbSet<Contact>  Contacts { get; set; }
        public DbSet<Feature>  Features { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Product> Products{ get; set; }
        public DbSet<Reservation>  Reservations { get; set; }
        public DbSet<Service>  Services { get; set; }
        public DbSet<Testimonial>  Testimonials { get; set; }
        public DbSet<Event> Events{ get; set; }
        public DbSet<Notification> Notifications{ get; set; }
        public DbSet<About>  Abouts { get; set; }
        public DbSet<EmployeeTask>  EmployeeTasks { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EmployeeTask>().ToTable("EmployeeTasks");

            modelBuilder.Entity<Event>().Property(x => x.Price).HasColumnType("decimal(18,2)");
        }
    }
}
