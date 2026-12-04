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
    internal class Member_Configurations : GymUserConfigurations<Member>
    {
        public new void  Configure( EntityTypeBuilder<Member>builder) 
        {
            builder.Property(x => x.CreateAt)
                
                .HasColumnName(name: "joinDate") 
                .HasDefaultValueSql(sql: "GETDATE()");
          base.Configure(builder);
        }
    }
}
