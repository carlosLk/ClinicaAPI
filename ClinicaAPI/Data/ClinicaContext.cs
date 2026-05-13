using Microsoft.EntityFrameworkCore;
using ClinicaAPI.Models;

namespace ClinicaAPI.Data
{
    public class ClinicaContext : DbContext
    {
        public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options)
        {
        }

        // Esta propiedad representa la tabla "Pacientes" en la base de datos
        public DbSet<Paciente> Pacientes { get; set; }
    }
}