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
    internal class Category_Configurations : IEntityTypeConfiguration<Category>
    {
        

        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(x => x.CategoryName).HasColumnType(typeName: "varchar").HasMaxLength(maxLength: 30);
            builder.Property(x => x.CreateAt).HasDefaultValueSql(sql: "GETDATE()");

            builder.HasData(

               new Category { Id = 1, CategoryName = "Cardio" },
               new Category { Id = 2, CategoryName = "Strength" },
               new Category { Id = 3, CategoryName = "Yoga" },
               new Category { Id = 4, CategoryName = "Boxing" },
               new Category { Id = 5, CategoryName = "CrossFit" }

               );
               
               
        
        }
    }
}
