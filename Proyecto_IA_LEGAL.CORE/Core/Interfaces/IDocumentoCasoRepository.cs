using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IDocumentoCasoRepository
    {
        Task<IEnumerable<DocumentoCaso>> GetAllDocumentoCasoAsync();
        Task<DocumentoCaso?> GetDocumentoCasoByIdAsync(long id);
        Task<long> CreateDocumentoCasoAsync(DocumentoCaso documentoCaso);
        Task<bool> UpdateDocumentoCasoAsync(DocumentoCaso documentoCaso);
        Task DeleteDocumentoCasoAsync(long id);
    }
}
