using Claims.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.API.Data.Configurations
{
    public class ClaimConfiguration : IEntityTypeConfiguration<Claim>
    {
        public void Configure(EntityTypeBuilder<Claim> builder)
        {
            builder.ToTable("claims");

            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedOnAdd();

            builder.Property(c => c.ClaimNumber).HasColumnName("claim_number").IsRequired().HasMaxLength(50);
            builder.Property(c => c.CustomerName).HasColumnName("customer_name").IsRequired().HasMaxLength(150);
            builder.Property(c => c.Amount).HasColumnName("amount").HasPrecision(18,2).IsRequired();
            builder.Property(c => c.Status).HasColumnName("status").IsRequired().HasMaxLength(30);
            builder.Property(c => c.CreatedAt).HasColumnName("created_at").IsRequired();

            builder.HasIndex(c => c.ClaimNumber).IsUnique();
        }
    }
}
