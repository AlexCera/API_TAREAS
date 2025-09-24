using API_TAREAS.Data;
using Microsoft.EntityFrameworkCore;

namespace API_TAREAS.Repositories
{
    public class GenericRepository<T>(DataContext context) : IGenericRepository<T> where T : class
    {
        private readonly DataContext _context = context;
        private readonly DbSet<T> _dbSet = context.Set<T>();

        // OBTENER TODO
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        // OBTENER UN REGISTRO ESPECIFICO POR ID
        public async Task<T> GetByIdAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            return entity ?? throw new InvalidOperationException("Entity not found (no encontrada)");
        }

        // AGREGAR NUEVO REGISTRO
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        // ACTUALIZAR EL REGISTRO
        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        // ELIMINAR UN REGISTRO
        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
