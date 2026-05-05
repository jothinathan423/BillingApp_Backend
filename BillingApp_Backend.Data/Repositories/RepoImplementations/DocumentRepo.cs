using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Models.RequestDTO;
using Microsoft.EntityFrameworkCore;

namespace BillingApp_Backend.Data.Repositories.RepoImplementations
{
    public class DocumentRepo : GenericRepository<Document>, IDocumentRepo
    {
        public DocumentRepo(DbContext context, bool isMoc = false) : base(context, isMoc)
        {
        }

        public async Task<Document> GetDuplicateDocumentAsync(DocUploadReqDto req, string folderName, int orgId)
        {
            var dupDoc = await GetFirstByAsync(x => x.DocName.ToUpper() == req.DocName.ToUpper() && x.OrganizationId == orgId
            && x.FolderName.ToUpper() == folderName.ToUpper() && x.ContentType == req.ContentType
            && x.IsDeleted == false && x.IsActive == true);

            return dupDoc;

        }
        public async Task<Document> GetDocumentByIdAsync(int docId, int orgId)
        {
            if (orgId == default)
            {
                return await GetFirstByAsync(x => x.DocumentId == docId
            && x.IsDeleted == false && x.IsActive == true)
                ?? throw new UserFriendlyException(ApiErrorCodeMessages.NODOC);
            }
            else
            {
                return await GetFirstByAsync(x => x.DocumentId == docId && x.OrganizationId == orgId
                && x.IsDeleted == false && x.IsActive == true)
                    ?? throw new UserFriendlyException(ApiErrorCodeMessages.NODOC);
            }

        }

        public async Task<List<Document>> GetDocumentByOrgIdAsync(int orgId)
        {
            var docs = await GetAllByAsync(x => x.OrganizationId == orgId
            && x.IsDeleted == false && x.IsActive == true);
            return docs;
        }
    }
}
