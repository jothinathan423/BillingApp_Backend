namespace BillingApp_Backend.Entity.Models.ResponseDTO
{
    public class RoleRespDto
    {
        public int Roleid { get; set; }

        public Guid RoleGuid { get; set; }

        public string RoleName { get; set; } = null!;
    }
}
