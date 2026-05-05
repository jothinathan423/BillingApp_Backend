using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;

namespace BillingApp_Backend.Bussiness.Services.ServiceInterfaces
{
    public interface IOrganizationService
    {
        Task<GenericAPIResponse<OrganizationRespDto>> CreateOrganization(OrganizationReqDto req);
        Task<GenericAPIResponse<OrganizationRespDto>> GetOrganziationByCode(string orgCode);
        Task<GenericAPIResponse<OrganizationRespDto>> GetOrganziationById(int orgId);
        Task<GenericAPIResponse<List<OrganizationRespDto>>> GetAllActiveOrganziation();
        Task<GenericAPIResponse<OrganizationRespDto>> UpdateOrganziationByCode(UpdateOrganizationReqDto req, string orgCode);
        Task<GenericAPIResponse<string>> DeleteOrganziationByCode(string orgCode);
        Task<GenericAPIResponse<string>> EnableOrganziationByCode(string orgCode);
        Task<GenericAPIResponse<string>> DisableOrgByCode(string orgCode);

    }
}
