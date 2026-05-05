using AutoMapper;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace BillingApp_Backend.Bussiness.Services.ServiceImplementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IOrganizationRepo _orgRepo;
        private readonly ICategoryRepo _catRepo;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public CategoryService(IOrganizationRepo organizationRepo, ICategoryRepo catRepo, IMapper mapper, IConfiguration configuration)
        {
            _orgRepo = organizationRepo;
            _catRepo = catRepo;
            _mapper = mapper;
            _config = configuration;
        }
        /// <summary>
        /// Create Category for the requested Organization, duplicates category for their organization not allowed
        /// </summary>
        /// <param name="organizationCode"></param>
        /// <param name="req"></param>
        /// <returns>Category</returns>
        public async Task<GenericAPIResponse<CategoryRespDto>> CreateCategory(string organizationCode, CategoryReqDto req)
        {
            var response = new GenericAPIResponse<CategoryRespDto>();
            try
            {
                Organization org = await _orgRepo.GetOrganizationByCodeAsync(organizationCode);

                await _catRepo.CheckDuplicateCategory(req, org.OrganizationId);

                Category category = _mapper.Map<Category>(req);
                category.CategoryCode = string.Concat(req.CategoryName.Substring(0, 3), "-", org.OrganizationCode.Split("-")[0], "-CAT").ToUpper();
                category.CreatedBy = "1";
                category.OrganizationId = org.OrganizationId;
                if (req.DocumentId != null && req.DocumentId > 0)
                    category.DocumentId = req.DocumentId;
                else
                    category.DocumentId = null;

                await _catRepo.AddAsync(category);

                Category cate = await _catRepo.ReloadEntityAsync(category);

                CategoryRespDto resp = _mapper.Map<CategoryRespDto>(cate);
                //resp.CategoryImage = CommonServiceMethods.ConstructDocumentUrl(cate, _config);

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
        /// <summary>
        /// Gets All Category which that organization is created
        /// </summary>
        /// <param name="organizationCode"></param>
        /// <returns>List of Category</returns>
        public async Task<GenericAPIResponse<List<CategoryRespDto>>> GetAllCategories(string organizationCode, bool needMenuItems)
        {
            var response = new GenericAPIResponse<List<CategoryRespDto>>();
            try
            {
                Organization org = await _orgRepo.GetOrganizationByCodeAsync(organizationCode);

                List<Category> categories = await _catRepo.GetCategoriesByOrg(org.OrganizationId, needMenuItems);

                var resp = _mapper.Map<List<CategoryRespDto>>(categories);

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
        /// <summary>
        /// GetCategoryByCode only if it belongs that organization
        /// </summary>
        /// <param name="organizationCode"></param>
        /// <param name="categoryCode"></param>
        /// <returns>Category</returns>
        public async Task<GenericAPIResponse<CategoryRespDto>> GetCategoryByCode(string organizationCode, string categoryCode)
        {
            var response = new GenericAPIResponse<CategoryRespDto>();
            try
            {
                Organization org = await _orgRepo.GetOrganizationByCodeAsync(organizationCode);

                Category category = await _catRepo.GetCategoryByCode(org.OrganizationId, categoryCode);

                var resp = _mapper.Map<CategoryRespDto>(category);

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
        /// <summary>
        /// GetCategoryByCode for Accessing any category code by SuperAdmin
        /// </summary>
        /// <param name="categoryCode"></param>
        /// <returns>Category</returns>
        public async Task<GenericAPIResponse<CategoryRespDto>> GetCategoryByCode(string categoryCode)
        {
            var response = new GenericAPIResponse<CategoryRespDto>();
            try
            {

                Category category = await _catRepo.GetCategoryByCode(categoryCode);

                var resp = _mapper.Map<CategoryRespDto>(category);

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
        /// <summary>
        /// Update the Category name only
        /// </summary>
        /// <param name="orgCode"></param>
        /// <param name="req"></param>
        /// <param name="categoryCode"></param>
        /// <returns>Category</returns>
        public async Task<GenericAPIResponse<CategoryRespDto>> UpdateCategory(string orgCode, CategoryUpdateReqDto req, string categoryCode)
        {
            var response = new GenericAPIResponse<CategoryRespDto>();
            try
            {
                Organization org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                Category category = await _catRepo.GetCategoryByCode(org.OrganizationId, categoryCode);

                //await _catRepo.CheckDuplicateCategory(req, org.OrganizationId, categoryCode);

                category.UpdatedBy = "1";
                category.UpdatedAt = DateTime.Now;
                category.DocumentId = req.DocumentId;
                //category.CategoryName = req.CategoryName;

                await _catRepo.UpdateAsync(category);

                var resp = _mapper.Map<CategoryRespDto>(category);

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
        /// <summary>
        /// Soft delete the Category based on the categorycode which belong to their organization
        /// </summary>
        /// <param name="orgCode"></param>
        /// <param name="categoryCode"></param>
        /// <returns>delete message</returns>
        public async Task<GenericAPIResponse<string>> DeleteCategoryByCode(string orgCode, string categoryCode)
        {
            var response = new GenericAPIResponse<string>();
            try
            {
                Organization org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                Category category = await _catRepo.GetCategoryByCode(org.OrganizationId, categoryCode, true);

                category.UpdatedBy = "1";
                category.UpdatedAt = DateTime.Now;
                category.IsDeleted = true;

                await _catRepo.UpdateAsync(category);

                //var resp = _mapper.Map<CategoryRespDto>(category);

                return response.SucceesResponse(ApiErrorCodeMessages.DELETECATSUCCESS);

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
        /// <summary>
        /// Disable their organization's Category
        /// </summary>
        /// <param name="orgCode"></param>
        /// <param name="categoryCode"></param>
        /// <returns>disable msg</returns>
        public async Task<GenericAPIResponse<string>> DisableCategoryByCode(string orgCode, string categoryCode)
        {
            var response = new GenericAPIResponse<string>();
            try
            {
                Organization org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                Category category = await _catRepo.GetCategoryByCode(org.OrganizationId, categoryCode);

                category.UpdatedBy = "1";
                category.UpdatedAt = DateTime.Now;
                category.IsActive = false;

                await _catRepo.UpdateAsync(category);

                //var resp = _mapper.Map<CategoryRespDto>(category);

                return response.SucceesResponse(ApiErrorCodeMessages.DISABLECATSUCCESS);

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
        /// <summary>
        /// Enable their organization's Category
        /// </summary>
        /// <param name="orgCode"></param>
        /// <param name="categoryCode"></param>
        /// <returns>Enable msg</returns>
        public async Task<GenericAPIResponse<string>> EnableCategoryByCode(string orgCode, string categoryCode)
        {
            var response = new GenericAPIResponse<string>();
            try
            {
                Organization org = await _orgRepo.GetOrganizationByCodeAsync(orgCode);

                Category category = await _catRepo.GetInactiveCategory(org.OrganizationId, categoryCode);

                category.UpdatedBy = "1";
                category.UpdatedAt = DateTime.Now;
                category.IsActive = true;

                await _catRepo.UpdateAsync(category);

                //var resp = _mapper.Map<CategoryRespDto>(category);

                return response.SucceesResponse(ApiErrorCodeMessages.ENABLECATSUCCESS);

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
    }
}
