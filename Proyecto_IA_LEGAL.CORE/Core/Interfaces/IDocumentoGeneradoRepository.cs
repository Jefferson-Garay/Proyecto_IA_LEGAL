using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IDocumentoGeneradoRepository
    {
        Task<IEnumerable<DocumentoGenerado>> GetAllDocumentoGeneradoAsync();
        Task<DocumentoGenerado?> GetDocumentoGeneradoByIdAsync(long id);
        Task<long> CreateDocumentoGeneradoAsync(DocumentoGenerado documentoGenerado);
        Task<bool> UpdateDocumentoGeneradoAsync(DocumentoGenerado documentoGenerado);
        Task DeleteDocumentoGeneradoAsync(long id);
    }
}
