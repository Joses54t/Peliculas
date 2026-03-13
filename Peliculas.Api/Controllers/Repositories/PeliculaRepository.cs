using Microsoft.EntityFrameworkCore;
using Peliculas.Api.Data;
using Peliculas.Api.Models;

namespace Peliculas.Api.Repositories
{
    public class PeliculaRepository : IPeliculaRepository
    {
        private readonly ApplicationDbContext _db;

        public PeliculaRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Pelicula>> ListarPeliculasAsync()
            => await _db.Peliculas
                .Include(p => p.Categoria)
                .AsNoTracking()
                .OrderBy(p => p.Titulo)
                .ToListAsync();

        public async Task<Pelicula?> ObtenerPeliculaPorIdAsync(int id)
            => await _db.Peliculas
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<List<Pelicula>> BuscarPeliculasAsync(string texto)
        {
            texto = texto.Trim();

            return await _db.Peliculas
                .Include(p => p.Categoria)
                .AsNoTracking()
                .Where(p => p.Titulo.Contains(texto))
                .OrderBy(p => p.Titulo)
                .ToListAsync();
        }

        public async Task<Pelicula> CrearPeliculaAsync(Pelicula pelicula)
        {
            _db.Peliculas.Add(pelicula);
            await _db.SaveChangesAsync();
            return pelicula;
        }

        public async Task ActualizarPeliculaAsync(Pelicula pelicula)
        {
            _db.Peliculas.Update(pelicula);
            await _db.SaveChangesAsync();
        }

        public async Task EliminarPeliculaAsync(Pelicula pelicula)
        {
            _db.Peliculas.Remove(pelicula);
            await _db.SaveChangesAsync();
        }
    }
}