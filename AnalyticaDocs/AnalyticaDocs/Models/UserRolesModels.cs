using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models
{
    public class RegionModel
    {
        public int Id { get; set; }

        [DisplayName("Region Name")]
        [Required]
        [StringLength(50)]
        public string RegionName { get; set; } = null!;

        [DisplayName("Region Code")]
        [Required]
        [StringLength(10)]
        public string RegionCode { get; set; } = null!;

        [DisplayName("Description")]
        [StringLength(500)]
        public string? Description { get; set; }

        [DisplayName("Status")]
        [Required]
        public string IsActive { get; set; } = "Y";

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; } = null!;

        public DateTime? ModifiedDate { get; set; }

        public string? ModifiedBy { get; set; }
    }

    public class UserRoleModel
    {
        [DisplayName("Role ID")]
        public int RoleId { get; set; }

        [DisplayName("Role Name")]
        [Required]
        [StringLength(50)]
        public string RoleName { get; set; } = null!;

        [DisplayName("Role Code")]
        [Required]
        [StringLength(20)]
        public string RoleCode { get; set; } = null!;

        [DisplayName("Description")]
        [StringLength(500)]
        public string? Description { get; set; }

        [DisplayName("Manage All Regions")]
        public bool CanManageAllRegions { get; set; }

        [DisplayName("Manage Own Region")]
        public bool CanManageOwnRegion { get; set; }

        [DisplayName("Create Users")]
        public bool CanCreateUsers { get; set; }

        [DisplayName("Manage Devices")]
        public bool CanManageDevices { get; set; }

        [DisplayName("Manage Modules")]
        public bool CanManageModules { get; set; }

        [DisplayName("Approve Surveys")]
        public bool CanApproveSurveys { get; set; }

        [DisplayName("Request Surveys")]
        public bool CanRequestSurveys { get; set; }

        [DisplayName("View All Surveys")]
        public bool CanViewAllSurveys { get; set; }

        [DisplayName("View Regional Surveys")]
        public bool CanViewRegionalSurveys { get; set; }

        [DisplayName("Generate Reports")]
        public bool CanGenerateReports { get; set; }

        [DisplayName("Report Scope")]
        [StringLength(50)]
        public string? ReportScope { get; set; }

        [DisplayName("Status")]
        public string IsActive { get; set; } = "Y";

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; } = "System";
    }

    public class SurveyRequestModel
    {
        public int Id { get; set; }

        [DisplayName("Requested By")]
        [Required]
        public int RequestedBy { get; set; }

        [DisplayName("Requested By")]
        public string? RequestedByUserName { get; set; }

        [DisplayName("Role")]
        public string? RequestedByRole { get; set; }

        [DisplayName("Requested Date")]
        public DateTime RequestedDate { get; set; }

        [DisplayName("Region")]
        [Required]
        public int RegionId { get; set; }

        [DisplayName("Region")]
        public string? RegionName { get; set; }

        public string? RegionCode { get; set; }

        [DisplayName("Survey Purpose")]
        [Required]
        [StringLength(500)]
        public string SurveyPurpose { get; set; } = null!;

        [DisplayName("Estimated Duration")]
        [StringLength(50)]
        public string? EstimatedDuration { get; set; }

        [DisplayName("Status")]
        public string RequestStatus { get; set; } = "Pending"; // Pending, Approved, Rejected

        [DisplayName("Approved By")]
        public int? ApprovedBy { get; set; }

        [DisplayName("Approved By")]
        public string? ApprovedByUserName { get; set; }

        [DisplayName("Approved Date")]
        public DateTime? ApprovedDate { get; set; }

        [DisplayName("Rejection Reason")]
        [StringLength(500)]
        public string? RejectionReason { get; set; }

        [DisplayName("Survey ID")]
        public int? SurveyId { get; set; }

        public string IsActive { get; set; } = "Y";
    }
}
