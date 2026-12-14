using CreditFlow.Common.Models.Base;
using CreditFlow.Domain.Entities;
using CreditFlow.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;

namespace CreditFlow.DataAccess
{
    public class CreditFlowDbContext : DbContext
    {
        public CreditFlowDbContext(DbContextOptions<CreditFlowDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<LoanProduct> LoanProducts { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Installment> Installments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentAllocation> PaymentAllocations { get; set; }
        public DbSet<CollectionAction> CollectionActions { get; set; }

        public string CurrentUserName { get; set; } = "system";

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CreditFlowDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges()
        {
            ApplyAuditFields();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditFields();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditFields()
        {
            var now = DateTime.UtcNow;
            foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreationDate = entry.Entity.CreationDate == default(DateTime) ? now : entry.Entity.CreationDate;
                    entry.Entity.CreateBy = string.IsNullOrWhiteSpace(entry.Entity.CreateBy) ? CurrentUserName : entry.Entity.CreateBy;
                    entry.Entity.ModifiedBy = string.IsNullOrWhiteSpace(entry.Entity.ModifiedBy) ? CurrentUserName : entry.Entity.ModifiedBy;
                }
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModificationDate = now;
                    entry.Entity.ModifiedBy = CurrentUserName;
                    entry.Property(x => x.CreationDate).IsModified = false;
                    entry.Property(x => x.CreateBy).IsModified = false;
                }
            }
        }
    }
}
