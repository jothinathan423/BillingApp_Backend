namespace BillingApp_Backend.Api.Common
{
    public class CommonAspMethods
    {
        public static async Task<byte[]> ConvertToByteArrayAsync(IFormFile file)
        {
            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                return memoryStream.ToArray();
            }
        }
        
    }
}
