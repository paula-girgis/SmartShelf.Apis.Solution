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
    public class UserCategoryConfiguration : IEntityTypeConfiguration<UserCategory>
    {
        public void Configure(EntityTypeBuilder<UserCategory> builder)
        {
            builder.HasKey(uc => new { uc.UserId, uc.CategoryId });

            builder.HasOne(uc => uc.User)
                   .WithMany(u => u.SelectedCategories)
                   .HasForeignKey(uc => uc.UserId);

            builder.HasOne(uc => uc.Category)
                   .WithMany()
                   .HasForeignKey(uc => uc.CategoryId);
        }
    }

}
