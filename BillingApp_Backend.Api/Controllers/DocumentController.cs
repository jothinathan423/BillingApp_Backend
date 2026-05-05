using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Api.Common;
using BillingApp_Backend.Api.Routes;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Entity.Common;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BillingApp_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _docService;

        public DocumentController(IDocumentService documentService)
        {
            _docService = documentService;
        }
        /// <summary>
        /// Uploads document into the server
        /// </summary>
        /// <param name="req"></param>
        /// <returns>Document object</returns>
        [HttpPost(ApiRoutes.UploadDoc)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<DocumentRespDto>))]
        public async Task<IActionResult> UploadDoc(IFormFile file)
        {
            try
            {
                var req = new DocUploadReqDto
                {
                    ContentType = file.ContentType,
                    DocName = CommonMethods.SanitizeFilename(file.FileName),
                    Filedata = await CommonAspMethods.ConvertToByteArrayAsync(file)
                };

                var resp = await _docService.UploadDocumentAsync(req);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Get Document by document Id and logged user organization Id.
        /// </summary>
        /// <param name="docId"></param>
        /// <returns>document</returns>
        [HttpGet(ApiRoutes.GetDocumentById)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<DocumentRespDto>))]
        public async Task<IActionResult> GetDocumentById(int docId)
        {
            try
            {
                var resp = await _docService.GetDocumentById(docId);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Get all documents based on the current user organization
        /// </summary>
        /// <returns>List of documents</returns>
        [HttpGet(ApiRoutes.GetDocumentsByOrgId)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<List<DocumentRespDto>>))]
        public async Task<IActionResult> GetDocumentsByOrgId()
        {
            try
            {
                var resp = await _docService.GetDocumentsByOrgId();
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
