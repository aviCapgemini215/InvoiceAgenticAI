using InvoiceAgenticAI.Models;
using Microsoft.EntityFrameworkCore;

namespace InvoiceAgenticAI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<InvoiceDocument> InvoiceDocuments { get; set; }
    }
}



