using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudyAbroad.Models;

namespace StudyAbroad.Data
{
    // ✅ Identity inteqrasiyası üçün bu baza sinfi istifadə olunmalıdır
    public class ApplicationDbContext : IdentityDbContext<AppUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<About> Abouts { get; set; }
        public DbSet<Animate> Animates { get; set; }
        public DbSet<CallHistory> CallHistories { get; set; }
        public DbSet<Communication> Communications { get; set; }
        public DbSet<Graduate> Graduates { get; set; }
        public DbSet<Slider> Slider { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<University> Universities { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        // Bu DbSet artıq lazım deyil, çünki Identity özü AppUser cədvəlini idarə edir:
        // public DbSet<AppUser> appUsers { get; set; } ❌ Silinməlidir!
    }
}
