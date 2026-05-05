namespace BillingApp_Backend.Entity.Models.ResponseDTO
{
    public class OrganizationRespDto
    {
        public int OrganizationId { get; set; }
        public string OrganizationCode { get; set; }
        public string OrganizationName { get; set; }
        public long ContactNo { get; set; }
        public string SPOCName { get; set; }
        public string SPOCEmailId { get; set; }
        public bool IsEmailIdVerified { get; set; }
        public bool IsContactNoVerified { get; set; }
    }
}
