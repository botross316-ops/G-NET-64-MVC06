using gymmanagement.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymmanagement.DAL.Date.configuration
{
    public class plan_configuratoin : IEntityTypeConfiguration<plan>
    {
        public void Configure(EntityTypeBuilder<plan> builder)
        {
            //builder.Property(x => x.Name).HasColumnType(typeName: "varchar").HasMaxLength(50);

            builder.Property(x => x.Description).HasMaxLength(150);

            builder.Property(x => x.Price).HasPrecision(10, 2);

            //builder.Property(C => C.CreatedAt).HasDefaultValueSql(sql: "GETDATE()");
        }
    }
}
