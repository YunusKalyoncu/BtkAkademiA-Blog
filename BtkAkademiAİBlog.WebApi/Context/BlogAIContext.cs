using BtkAkademiAİBlog.WebApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace BtkAkademiAİBlog.WebApi.Context
{
    public class BlogAIContext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=YUNUS\\SQLEXPRESS;initial catalog=BlogAkademiAIBlogDb;integrated security=True");
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<TradingVideo> TradingVideos { get; set; }
        
    }
}
