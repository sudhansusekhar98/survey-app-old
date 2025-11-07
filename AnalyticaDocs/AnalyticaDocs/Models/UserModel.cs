using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnalyticaDocs.Models
{
    public class UserModel
    {
        [DisplayName("User ID")]
        public int? UserId { get; set; }

        [DisplayName("Login ID")]
        [Required]
        public string LoginId { get; set; } = null!;

        [DisplayName("User Name")]
        [Required]
        public string LoginName { get; set; } = null!;

        [DisplayName("Password")]
        [Required]
        public string LoginPassword { get; set; } = null!;

        [DisplayName("Role")]
        [Required]
        public int RoleId { get; set; }

        [DisplayName("Region")]
        public int? RegionId { get; set; } // NULL for Super Admin (manages all regions)

        [DisplayName("Status")]
        [Required] 
        public string ISActive { get; set; } = null!;

        public int? CreateBy { get; set; }

        [DisplayName("Role")]
        [NotMapped]
        public string? RoleName { get; set; }

        [DisplayName("Region")]
        [NotMapped]
        public string? RegionName { get; set; }

        [NotMapped]
        public string? RegionCode { get; set; }

        [NotMapped]
        public string? ISActivedesc { get; set; }

        public DateTime? LastLoginDate { get; set; }

        // Role Permissions (loaded from UserRoles table)
        [NotMapped]
        public bool CanManageAllRegions { get; set; }

        [NotMapped]
        public bool CanManageOwnRegion { get; set; }

        [NotMapped]
        public bool CanCreateUsers { get; set; }

        [NotMapped]
        public bool CanManageDevices { get; set; }

        [NotMapped]
        public bool CanManageModules { get; set; }

        [NotMapped]
        public bool CanApproveSurveys { get; set; }

        [NotMapped]
        public bool CanRequestSurveys { get; set; }

        [NotMapped]
        public bool CanViewAllSurveys { get; set; }

        [NotMapped]
        public bool CanViewRegionalSurveys { get; set; }

        [NotMapped]
        public bool CanGenerateReports { get; set; }

        [NotMapped]
        public string? ReportScope { get; set; } // 'All', 'Regional', 'Own'

        public List<SelectListItem> StatusOptions => new List<SelectListItem>
        {
            new SelectListItem { Text = "", Value = "", Selected = true},
            new SelectListItem { Text = "Active", Value = "Y" },
            new SelectListItem { Text = "Deactive", Value = "N" }
        };

        public List<SelectListItem> RoleOptions => new List<SelectListItem>
        {
            new SelectListItem { Text = "", Value = "" ,Selected = true },
            new SelectListItem { Text = "Super Admin", Value = "100" },
            new SelectListItem { Text = "Admin", Value = "101" },
            new SelectListItem { Text = "Supervisor", Value = "102" },
            new SelectListItem { Text = "Surveyor", Value = "103" }
        };

        // Region dropdown will be populated from database
        [NotMapped]
        public List<SelectListItem> RegionOptions { get; set; } = new List<SelectListItem>();

        [DisplayName("Mobile No")]
        [Required]
        public string MobileNo { get; set; } = null!;

        [DisplayName("Email ID")]
        [Required]
        public string EmailID { get; set; } = null!;

        public int Srno { get; set; }

        // Helper method to check if user has specific permission
        public bool HasPermission(string permissionType)
        {
            return permissionType switch
            {
                "ManageAllRegions" => CanManageAllRegions,
                "ManageOwnRegion" => CanManageOwnRegion,
                "CreateUsers" => CanCreateUsers,
                "ManageDevices" => CanManageDevices,
                "ManageModules" => CanManageModules,
                "ApproveSurveys" => CanApproveSurveys,
                "RequestSurveys" => CanRequestSurveys,
                "ViewAllSurveys" => CanViewAllSurveys,
                "ViewRegionalSurveys" => CanViewRegionalSurveys,
                "GenerateReports" => CanGenerateReports,
                _ => false
            };
        }
    }
}
