using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Entity.Models.RequestDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Data.Repositories.IRepositories
{
    public interface IDocumentRepo : IGenericRepository<Document>
    {
        Task<Document> GetDuplicateDocumentAsync(DocUploadReqDto req, string folderName, int orgId);
        Task<Document> GetDocumentByIdAsync(int docId, int orgId = default);
        Task<List<Document>> GetDocumentByOrgIdAsync(int orgId);
    }
}
