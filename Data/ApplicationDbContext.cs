using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CORE_Clinica.Models;

namespace Clinica_Agora_Vai.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<CORE_Clinica.Models.Paciente> Paciente { get; set; } = default!;
        public DbSet<CORE_Clinica.Models.Medico> Medico { get; set; } = default!;
        public DbSet<CORE_Clinica.Models.Consulta> Consulta { get; set; } = default!;
    }
}