using AutoMapper;
using BillingApp_Backend.Bussiness.Infrastructure.CurrentUser;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Common;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Constants.JWTClaims;
using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingApp_Backend.Bussiness.Services.ServiceImplementations
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepo _docRepo;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;
        private readonly IOrganizationRepo _orgRepo;
        private readonly HttpContext? _httpContext;

        public DocumentService(IDocumentRepo documentUploadRepo, IConfiguration configuration, IMapper mapper,
            IOrganizationRepo organizationRepo, IHttpContextAccessor httpContext)
        {
            _docRepo = documentUploadRepo;
            _config = configuration;
            _mapper = mapper;
            _orgRepo = organizationRepo;
            _httpContext = httpContext.HttpContext;
        }

        public async Task<GenericAPIResponse<DocumentRespDto>> UploadDocumentAsync(DocUploadReqDto req)
        {
            var response = new GenericAPIResponse<DocumentRespDto>();
            try
            {
                string orgCode = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.OrganizationCode);
                var org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                if (req.Filedata == null || req.Filedata.Length == 0)
                    throw new UserFriendlyException(ApiErrorCodeMessages.FILEEMPTY);

                string docsUploadPath = Path.Combine(_config.GetSection("MediaPath")["BasePath"],
                    _config.GetSection("MediaPath")["DocsUploadPath"], org.OrganizationId.ToString());

                await CommonMethods.SaveFileLocal(req.Filedata, docsUploadPath, req.DocName);

                var folderName = _config.GetSection("MediaPath")["DocsUploadPath"];

                string currentUserId = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.UserId);

                var dupDoc = await _docRepo.GetDuplicateDocumentAsync(req, folderName, org.OrganizationId);
                Document finalRespDoc;
                if (dupDoc == null)
                {
                    Document document = _mapper.Map<Document>(req);

                    document.FolderName = folderName;
                    document.OrganizationId = org.OrganizationId;
                    document.CreatedBy = currentUserId;

                    finalRespDoc = await _docRepo.AddAsync(document);
                }
                else
                {
                    dupDoc.UpdatedAt = DateTime.UtcNow;
                    dupDoc.UpdatedBy = currentUserId;
                    finalRespDoc = await _docRepo.UpdateAsync(dupDoc);
                }

                var resp = _mapper.Map<DocumentRespDto>(finalRespDoc);

                return response.SucceesResponse(resp);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
        public async Task<GenericAPIResponse<DocumentRespDto>> GetDocumentById(int docId)
        {
            var response = new GenericAPIResponse<DocumentRespDto>();
            try
            {
                string orgCode = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.OrganizationCode);
                var org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                var result = await GetDocuments(org.OrganizationId, docId);

                return response.SucceesResponse(result.FirstOrDefault());
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }

        public async Task<GenericAPIResponse<List<DocumentRespDto>>> GetDocumentsByOrgId()
        {
            var response = new GenericAPIResponse<List<DocumentRespDto>>();
            try
            {
                string orgCode = UserClaims.GetCurrentUserClaim(_httpContext, AppJwtClaims.OrganizationCode);
                var org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                var result = await GetDocuments(org.OrganizationId);

                return response.SucceesResponse(result);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
        private async Task<List<DocumentRespDto>> GetDocuments(int orgId, int? docId = null)
        {
            List<Document> docs = new();
            if (docId != null)
            {
                var document = await _docRepo.GetDocumentByIdAsync(docId.Value, orgId);
                if (document != null)
                    docs.Add(document);
            }
            else
            {
                docs = await _docRepo.GetDocumentByOrgIdAsync(orgId);
            }

            var result = _mapper.Map<List<DocumentRespDto>>(docs);
            return result;
        }
    }
}
