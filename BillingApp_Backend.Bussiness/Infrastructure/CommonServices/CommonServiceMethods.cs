using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Entity.Common;
using Microsoft.Extensions.Configuration;

namespace BillingApp_Backend.Bussiness.Infrastructure.CommonServices
{
    public class CommonServiceMethods
    {
        public static string? ConstructDocumentUrl(Document req, IConfiguration _config)
        {
            try
            {
                if (req != null && _config != null)
                {
                    //document url generation
                    string documentServerBaseUrl = _config.GetSection("MediaPath")["DocumentServerBaseUrl"];

                    return CommonMethods.ConstructUrlPath(documentServerBaseUrl, req.FolderName,
                       req.OrganizationId.ToString(), req.DocName);
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
