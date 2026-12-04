using gymmanagement.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymmanagement.DAL.Date.configuration
{
    internal class Session_Configurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(t =>
            { 
                 t.HasCheckConstraint("CK_Session_Capacity", "[Capacity] BETWEEN 1 AND 20");
                 t.HasCheckConstraint("CK_Session_EndDate", " EndDate> StartDate");


        });
             
            
            
        }
    }
}
