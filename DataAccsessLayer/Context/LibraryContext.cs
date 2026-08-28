using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Library.EntityLayer.Entities;

namespace Library.DataAccsessLayer.Context
{
    public class LibraryContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=DESKTOP-2CN9UL7\\SQLEXPRESS;initial catalog=LibraryDb;integrated security=true;TrustServerCertificate=true");
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<NewsletterSubscriber> NewsletterSubscribers { get; set; }
        public DbSet<Borrow> Borrows { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryID)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Borrow>()
                .HasOne(b=>b.Book)
                .WithMany(c=>c.Borrows)
                .HasForeignKey(b=>b.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Borrow>()
                .HasOne(b=>b.Member)
                .WithMany(c=>c.Borrows)
                .HasForeignKey(b=> b.MemberID)  
                .OnDelete(DeleteBehavior.Restrict);

        }

    }
}
