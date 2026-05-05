using BillingApp_Backend.Api.Routes;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Serilog;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using System.Threading;

namespace BillingApp_Backend.Api.Controllers
{
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService appUserService)
        {
            _authService = appUserService;
        }
        /// <summary>
        /// Authenticate the User and Generate JWT token
        /// </summary>
        /// <param name="req"></param>
        /// <returns>Token</returns>
        [AllowAnonymous]
        [HttpPost(ApiRoutes.Authenticate)]
        [SwaggerResponse(200, type: typeof(GenericAPIResponse<AuthResp>))]
        public async Task<IActionResult> Authenticate(AuthReq req)
        {
            try
            {
                var result = await _authService.AuthenticateUser(req);
                //var result = new GenericAPIResponse<string>();
                return StatusCode(result.StatusCode, result);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new GenericAPIResponse<string>()
                    .InternalErrorResponse(ex.Message));
            }
            //finally
            //{
            //    Log.Information($",Method: {Request.Method},Request : {Request.Path}, RequestBody:{string.Empty}, Response : {JsonConvert.SerializeObject(response)}");
            //}
        }
        [Authorize]
        [HttpGet(ApiRoutes.test)]
        public IActionResult test()
        {
            return Ok("working");
        }
    }
}
