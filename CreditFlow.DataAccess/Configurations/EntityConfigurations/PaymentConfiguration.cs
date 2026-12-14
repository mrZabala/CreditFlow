using CreditFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditFlow.DataAccess.Configurations.EntityConfigurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments", "billing");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ReceiptNumber).IsRequired().HasMaxLength(30);
            builder.HasIndex(x => x.ReceiptNumber).IsUnique();
            builder.Property(x => x.TotalPaid).HasPrecision(18, 2);
            builder.Property(x => x.ReferenceNumber).HasMaxLength(100);
            builder.HasOne(x => x.Loan).WithMany().HasForeignKey(x => x.LoanId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
