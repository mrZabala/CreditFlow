using CreditFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditFlow.DataAccess.Configurations.EntityConfigurations
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("Clients", "crm");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DocumentNumber).IsRequired().HasMaxLength(30);
            builder.HasIndex(x => x.DocumentNumber).IsUnique();
            builder.Property(x => x.MonthlyIncome).HasPrecision(18, 2);
            builder.Property(x => x.CreditLimit).HasPrecision(18, 2);
        }
    }
}
