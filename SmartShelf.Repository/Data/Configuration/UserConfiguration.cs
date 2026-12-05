using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SmartShelf.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Repository.Data.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.HasIndex(u => u.Email).IsUnique();

            builder.Property(u=>u.IsAdmin).HasDefaultValue(false);

            builder.HasMany(u => u.Reviews)
                   .WithOne(r => r.User)
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.Favorites)
                   .WithOne(f => f.User)
                   .HasForeignKey(f => f.UserId);

            builder.HasMany(u => u.History)
                   .WithOne(h => h.User)
                   .HasForeignKey(h => h.UserId);

            builder.HasMany(u => u.SelectedCategories)
                   .WithOne(sc => sc.User)
                   .HasForeignKey(sc => sc.UserId);
        }
    }

}
