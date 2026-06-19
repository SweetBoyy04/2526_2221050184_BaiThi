namespace baithi.Data
{
    using Microsoft.EntityFrameworkCore;
    using baithi.Models;

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

    }}