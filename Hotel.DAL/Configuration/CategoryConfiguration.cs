using Hotel.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.DAL.Configuration
{
    internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasQueryFilter(c => !c.IsDeleted);
            builder.HasData
            (
                new Category
                {
                    Id = 1,
                    Type = "single",
                    Description = "Delicious grilled burgers",
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)
                },
                new Category
                {
                    Id = 2,
                    Type = "Double",
                    Description = "Juicy beef burgers",
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)
                },
                new Category
                {
                    Id = 3,
                    Type ="Triple",
                    Description = "Delicious grilled pizza",
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)

        }


            );
        }
    }
}
