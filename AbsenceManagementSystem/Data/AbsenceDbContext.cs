namespace AbsenceManagementSystem.Data
{
    using System;
    using AbsenceManagementSystem.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

    public class AbsenceDbContext : IdentityDbContext<ApplicationUser>
    {
        public AbsenceDbContext(DbContextOptions<AbsenceDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Group>().HasCheckConstraint("CK_Groups_AgeGroup", "[AgeGroup] BETWEEN 3 AND 6");
            builder.Entity<Absence>().HasCheckConstraint("CK_Absences_Type", "[Type] BETWEEN 1 AND 3");
            builder.Entity<Group>().HasIndex(g => g.Name).IsUnique();
            builder.Entity<Absence>().HasIndex(a => new { a.ChildId, a.Date }).IsUnique();
        }

        public virtual DbSet<Absence> Absences { get; set; } = null!;

        public virtual DbSet<Child> Children { get; set; } = null!;

        public virtual DbSet<Group> Groups { get; set; } = null!;

        public virtual DbSet<Teacher> Teachers { get; set; } = null!;
    }
}

