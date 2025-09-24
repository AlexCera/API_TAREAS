using API_TAREAS.Models;
using Microsoft.EntityFrameworkCore;

namespace API_TAREAS.Data
{
    public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
    {
        public DbSet<Usuario> Usuarios { get; set; }
        
        public DbSet<Tarea> Tareas { get; set; }
    }
}
