using Microsoft.EntityFrameworkCore;
using Portfoilo.Models;
using System.Collections.Generic;

namespace Portfoilo.Database
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Certification> Certifications { get; set; }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<Experience> Experience { get; set; }
        //public DbSet<Certification> Certifications { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
      
    }
    

    }