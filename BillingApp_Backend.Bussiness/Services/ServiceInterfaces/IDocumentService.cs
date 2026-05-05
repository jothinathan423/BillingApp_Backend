using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Bussiness.Services.ServiceInterfaces
{
    public interface IDocumentService
    {
        Task<GenericAPIResponse<DocumentRespDto>> UploadDocumentAsync(DocUploadReqDto req);
        Task<GenericAPIResponse<DocumentRespDto>> GetDocumentById(int docId);
        Task<GenericAPIResponse<List<DocumentRespDto>>> GetDocumentsByOrgId();
    }
}
