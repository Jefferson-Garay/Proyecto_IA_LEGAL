using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class ArticuloRepository : IArticuloRepository
    {
        private readonly LegalAiContext _context;

        public ArticuloRepository(LegalAiContext context)
        {
            _context = context;
        }


        // Get all articulosincronico
        public IEnumerable<Articulo> GetAllArticulos()
        {
            var articulos = _context
                            .Articulo
                            //.Include(a => a.IdLeyNavigation)                // <- descomenta si quieres incluir la Ley
                            //.Include(a => a.VersionArticulo)                // <- descomenta si quieres incluir versiones
                            .OrderBy(a => a.IdArticulo)
                            .ToList();
            return articulos;
        }

        public async Task<IEnumerable<Articulo>> GetAllArticulosAsync()
        {
            return await _context.Articulo
                                 //.Include(a => a.IdLeyNavigation)
                                 //.Include(a => a.VersionArticulo)
                                 .OrderBy(a => a.IdArticulo)
                                 .ToListAsync();
        }

        //update
        public async Task<bool> UpdateArticuloAsync(Articulo articulo)
        {
            bool result = false;

            // Trae el existente por PK
            var existing = await _context.Articulo.FindAsync(articulo.IdArticulo);
            if (existing != null)
            {
                // Mapea SOLO las propiedades que quieres permitir actualizar
                existing.Numero = articulo.Numero;
                existing.Encabezado = articulo.Encabezado;
                existing.IdLey = articulo.IdLey;

                _context.Articulo.Update(existing);
                await _context.SaveChangesAsync();
                result = true;
            }
            return result;
        }

        //crear
        public async Task<long> CreateArticuloAsync(Articulo articulo)
        {
            await _context.Articulo.AddAsync(articulo);
            await _context.SaveChangesAsync();
            return articulo.IdArticulo; // EF asigna el Id al guardar
        }


        //delete
        public async Task DeleteArticuloAsync(long id)
        {
            var articulo = await _context.Articulo.FindAsync(id);
            if (articulo != null)
            {
                _context.Articulo.Remove(articulo);
                await _context.SaveChangesAsync();
            }
        }


    }





}
 