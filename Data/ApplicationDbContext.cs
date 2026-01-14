using Darius_Iacob_L4.Models; // Asigură-te că aici e namespace-ul corect pentru modelele tale
using Microsoft.EntityFrameworkCore;

namespace Darius_Iacob_L4.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Aceasta este "tabela" din baza de date
        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}