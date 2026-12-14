using CreditFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditFlow.DataAccess.Configurations.EntityConfigurations
{
    public class InstallmentConfiguration : IEntityTypeConfiguration<Installment>
    {
        public void Configure(EntityTypeBuilder<Installment> builder)
        {
            builder.ToTable("Installments", "lending");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PrincipalAmount).HasPrecision(18, 2);
            builder.Property(x => x.InterestAmount).HasPrecision(18, 2);
            builder.Property(x => x.LateFeeAmount).HasPrecision(18, 2);
            builder.Property(x => x.TotalDue).HasPrecision(18, 2);
            builder.Property(x => x.AmountPaid).HasPrecision(18, 2);
            builder.HasOne(x => x.Loan).WithMany(x => x.Installments).HasForeignKey(x => x.LoanId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
