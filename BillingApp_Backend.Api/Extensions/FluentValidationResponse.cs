using BillingApp_Backend.Entity.ResponseModels;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using Microsoft.AspNetCore.Mvc;

namespace BillingApp_Backend.Api.Extensions
{
    public static class FluentValidationResponse
    {
        public static IMvcBuilder ConfigureFluentValidationResponse(this IMvcBuilder builder)
        {
            //overriding default badrequest response message
            builder.ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = actionContext =>
                {
                    var modelState = actionContext.ModelState;
                    var errors = modelState.Where(x => x.Value.Errors.Any())
                                 .SelectMany(x => x.Value.Errors, (y, z) => new { Field = y.Key, z.ErrorMessage })
                                 .GroupBy(x => x.Field)
                                 .Select(group => $"{group.Key}: {string.Join(", ", group.Select(error => error.ErrorMessage))}")
                                 .ToList();
                    return new BadRequestObjectResult(new GenericAPIResponse<string>()
                        .BuildResponse(StatusCodes.Status400BadRequest, ApiErrorCodeMessages.FAILURE, errors));
                };
            });

            return builder;
        }
    }
}
