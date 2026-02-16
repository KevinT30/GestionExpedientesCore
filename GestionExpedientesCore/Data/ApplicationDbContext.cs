using Microsoft.EntityFrameworkCore;
using GestionExpedientesCore.Models;

namespace GestionExpedientesCore.Data
{
    public class ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options
        ) : DbContext(options)
    {
        public DbSet<Estudiante> Estudiantes { get; set; } = null!;
    }
}
