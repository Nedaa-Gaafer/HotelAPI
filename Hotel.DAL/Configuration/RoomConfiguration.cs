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
    internal class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.HasOne(r => r.Category).WithMany(c => c.Rooms).HasForeignKey(r => r.CategoryId).OnDelete(DeleteBehavior.Restrict);
           
            builder.HasOne(r=> r.User).WithMany(u=> u.Rooms).HasForeignKey(r=> r.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasQueryFilter(c => !c.IsDeleted);
            builder.Property(r=> r.RoomNumber).IsRequired();

            builder.HasData
            (
                new Room
                {
                    Id= 1,
                    RoomNumber=101,
                    PricePerNight=300.00m,
                    CategoryId=1,
                    Floor=1,
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)
                },
                new Room
                {
                    Id = 2,
                    RoomNumber = 102,
                    PricePerNight = 300.00m,
                    CategoryId = 1,
                    Floor = 1,
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)
                },
                new Room
                {
                    Id = 3,
                    RoomNumber = 103,
                    PricePerNight = 200.00m,
                    CategoryId = 2,
                    Floor = 1,
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)
                },
                new Room
                {
                    Id = 4,
                    RoomNumber = 104,
                    PricePerNight = 300.00m,
                    CategoryId = 1,
                    Floor = 1,
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)
                },
                new Room
                {
                    Id = 5,
                    RoomNumber = 201,
                    PricePerNight = 200.00m,
                    CategoryId = 2,
                    Floor = 2,
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)
                },
                new Room
                {
                    Id = 6,
                    RoomNumber = 105,
                    PricePerNight = 150.00m,
                    CategoryId = 3,
                    Floor = 1,
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)
                },
                new Room
                {
                    Id = 7,
                    RoomNumber = 301,
                    PricePerNight = 150.00m,
                    CategoryId = 3,
                    Floor = 3,
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)
                },
                new Room
                {
                    Id = 8,
                    RoomNumber = 302,
                    PricePerNight = 300.00m,
                    CategoryId = 1,
                    Floor = 3,
                    CreatedAt = new DateTime(2025, 10, 31, 21, 33, 48, 783, DateTimeKind.Utc)
                }

                );
        }
    }
}
