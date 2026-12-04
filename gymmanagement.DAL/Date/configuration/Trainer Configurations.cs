using gymmanagement.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Date.configuration
{
    internal class Trainer_Configurations:GymUserConfigurations<Trainer>
    {
        public new  void configuration(EntityTypeBuilder<Trainer>builder)
        {
            builder.Property(x => x.CreateAt).HasColumnName(name: "HireDate")
                .HasDefaultValueSql(sql: "GETDATE()");
            Configure(builder);
        
        }
    }
}
