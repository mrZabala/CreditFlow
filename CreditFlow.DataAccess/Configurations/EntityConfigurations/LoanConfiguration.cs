using CreditFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditFlow.DataAccess.Configurations.EntityConfigurations
{
    public class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.ToTable("Loans", "lending");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.LoanNumber).IsRequired().HasMaxLength(30);
            builder.HasIndex(x => x.LoanNumber).IsUnique();
            builder.Property(x => x.PrincipalAmount).HasPrecision(18, 2);
            builder.Property(x => x.InterestRate).HasPrecision(18, 2);
            builder.Property(x => x.LateFeeRate).HasPrecision(18, 2);
            builder.Property(x => x.TotalAmount).HasPrecision(18, 2);
            builder.Property(x => x.RemainingBalance).HasPrecision(18, 2);
            builder.HasOne(x => x.Client).WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.LoanProduct).WithMany().HasForeignKey(x => x.LoanProductId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
