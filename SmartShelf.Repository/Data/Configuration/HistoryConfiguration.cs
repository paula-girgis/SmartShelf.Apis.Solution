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
    public class HistoryConfiguration : IEntityTypeConfiguration<History>
    {
        public void Configure(EntityTypeBuilder<History> builder)
        {
            builder.HasKey(h => h.Id);

            builder.HasOne(h => h.User)
                   .WithMany(u => u.History)
                   .HasForeignKey(h => h.UserId);

            builder.HasOne(h => h.Book)
                   .WithMany(b => b.History)
                   .HasForeignKey(h => h.BookId);
        }
    }

}
