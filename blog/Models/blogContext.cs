using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace blog.Models
{
    public class blogContext : IdentityDbContext<IdentityUser>
    {
        public blogContext(DbContextOptions<blogContext> options): base(options) {}

        public DbSet<Post> Posts { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<PostTag> PostTags { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Post>(i =>
            {
                i.HasKey(p => p.Id);

                i.HasOne(p => p.Author)
                      .WithMany()
                      .HasForeignKey(p => p.AuthorId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Tag>(i =>
            {
                i.HasKey(t => t.Id);
            });

            builder.Entity<PostTag>(i =>
            {
                i.HasKey(p => new { p.PostId, p.TagId });

                i.HasOne(p => p.Post)
                      .WithMany(p => p.PostTags)
                      .HasForeignKey(pt => pt.PostId);

                i.HasOne(p => p.Tag)
                      .WithMany(t => t.PostTags)
                      .HasForeignKey(pt => pt.TagId);
            });
        }
    }

}

