namespace BillingApp_Backend.Entity.Models.ResponseDTO
{
    public class AuthResp
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public long MobileNo { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string Token { get; set; }
        public string? ProfilePic { get; set; }
    }
}
