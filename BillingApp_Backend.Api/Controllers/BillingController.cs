using BillingApp_Backend.Api.Routes;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Entity.Constants.Roles;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BillingApp_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    public class BillingController : ControllerBase
    {
        private readonly IBillingService _billingService;

        public BillingController(IBillingService billingService)
        {
            _billingService = billingService;
        }

        [HttpPost(ApiRoutes.SaveBillingOrders)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<string>))]
        public async Task<IActionResult> SaveBillingOrders(SaveBillingOrderReqDto req)
        {
            try
            {
                var resp = await _billingService.SaveBillingOrders(req);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SuperAdmin_SubAdmin)]
        [HttpPost(ApiRoutes.GetBillings)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<BillingsRespDto>))]
        public async Task<IActionResult> GetBillings(GetBillingsReqDto req)
        {
            try
            {
                var resp = await _billingService.GetBillings(req);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = AuthRole.SuperAdmin_SubAdmin)]
        [HttpGet(ApiRoutes.GetOrdersByBillingId)]
        [SwaggerResponse(StatusCodes.Status200OK, type: typeof(GenericAPIResponse<BillOrdersRespDto>))]
        public async Task<IActionResult> GetOrdersByBillingId(int billingId)
        {
            try
            {
                var resp = await _billingService.GetOrdersByBillingId(billingId);
                return StatusCode(resp.StatusCode, resp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
