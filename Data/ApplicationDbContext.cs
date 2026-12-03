using ApexFitness.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Data
{
    // IdentityDbContext<ApplicationUser> gives you AspNetUsers, AspNetRoles,
    // AspNetUserRoles, etc. for free — this is what "real" Identity auth runs on.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
        }

        public DbSet<Gym> Gyms { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<MembershipPlan> MembershipPlans { get; set; }
        public DbSet<GymClass> GymClasses { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<CafeItem> CafeItems { get; set; }
        public DbSet<CafeSale> CafeSales { get; set; }

        public DbSet<SubscriptionPlanConfig> SubscriptionPlans { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Gym)
                .WithMany(g => g.Users)
                .HasForeignKey(u => u.GymId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Member>()
                .HasOne(m => m.Gym)
                .WithMany(g => g.Members)
                .HasForeignKey(m => m.GymId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Trainer>()
                .HasOne(t => t.Gym)
                .WithMany(g => g.Trainers)
                .HasForeignKey(t => t.GymId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<MembershipPlan>()
                .HasOne(p => p.Gym)
                .WithMany()
                .HasForeignKey(p => p.GymId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<GymClass>()
                .HasOne(c => c.Gym)
                .WithMany()
                .HasForeignKey(c => c.GymId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<GymClass>()
                .HasOne(c => c.Trainer)
                .WithMany()
                .HasForeignKey(c => c.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Attendance>()
                .HasOne(a => a.Gym)
                .WithMany()
                .HasForeignKey(a => a.GymId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Attendance>()
                .HasOne(a => a.Member)
                .WithMany()
                .HasForeignKey(a => a.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Payment>()
                .HasOne(p => p.Gym)
                .WithMany()
                .HasForeignKey(p => p.GymId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Payment>()
                .HasOne(p => p.Member)
                .WithMany()
                .HasForeignKey(p => p.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Expense>()
                .HasOne(e => e.Gym)
                .WithMany()
                .HasForeignKey(e => e.GymId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CafeItem>()
                .HasOne(c => c.Gym)
                .WithMany()
                .HasForeignKey(c => c.GymId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CafeSale>()
                .HasOne(s => s.Gym)
                .WithMany()
                .HasForeignKey(s => s.GymId)
                .OnDelete(DeleteBehavior.Cascade);

            // Restrict — a sale record shouldn't vanish or auto-delete if the item,
            // member, or trainer it references is later removed; each of those has
            // its own delete rule elsewhere already.
            builder.Entity<CafeSale>()
                .HasOne(s => s.CafeItem)
                .WithMany()
                .HasForeignKey(s => s.CafeItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CafeSale>()
                .HasOne(s => s.Member)
                .WithMany()
                .HasForeignKey(s => s.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CafeSale>()
                .HasOne(s => s.Trainer)
                .WithMany()
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Links a Gym to the plan template it was created under (nullable —
            // stays fine if the template gets deleted later)
            builder.Entity<Gym>()
                .HasOne(g => g.PlanTemplate)
                .WithMany()
                .HasForeignKey(g => g.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}