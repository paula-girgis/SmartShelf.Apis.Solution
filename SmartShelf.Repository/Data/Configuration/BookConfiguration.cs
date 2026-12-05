using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartShelf.Core.Entities;

namespace SmartShelf.Repository.Data.Configuration
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Id)
                   .HasMaxLength(20)  // For ISBN-style string IDs
                   .HasColumnType("VARCHAR(20)");

            builder.Property(b => b.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(b => b.Author)
                   .IsRequired()
                   .HasMaxLength(150);

            //builder.Property(b => b.Description)
            //       .HasColumnType("NVARCHAR(2000)");


            builder.Property(b => b.FileUrl)
                   .HasMaxLength(500);

            builder.Property(b => b.PublishedYear)
                   .IsRequired();

            builder.Property(b => b.AverageRating)
                   .IsRequired()
                   .HasDefaultValue(0.0)
                   .HasPrecision(3, 2);

            builder.Property(b => b.NumPages)
                   .IsRequired();

            builder.Property(b => b.LinkBook)
                   .HasMaxLength(500);

            // Relationships
            builder.HasOne(b => b.Category)
                   .WithMany(c => c.Books)
                   .HasForeignKey(b => b.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(b => b.Reviews)
                   .WithOne(r => r.Book)
                   .HasForeignKey(r => r.BookId);

            builder.HasMany(b => b.Favorites)
                   .WithOne(f => f.Book)
                   .HasForeignKey(f => f.BookId);

            builder.HasMany(b => b.History)
                   .WithOne(h => h.Book)
                   .HasForeignKey(h => h.BookId);
        }
    }
}
