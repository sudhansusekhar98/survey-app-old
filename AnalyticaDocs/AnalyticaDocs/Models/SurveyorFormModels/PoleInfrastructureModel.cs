using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
        public class CantileverVM
        {
            public int Id { get; set; }
            public int PoleVMId { get; set; }
            
            [StringLength(50)]
            public string Length { get; set; } = "";
            
            public int Quantity { get; set; } = 1;
        }

        public class PoleVM
        {
            public int Id { get; set; }
            public int PoleInfrastructureModelId { get; set; }
            
            [StringLength(50)]
            public string PoleType { get; set; } = "";
            
            public List<CantileverVM> Cantilevers { get; set; } = new List<CantileverVM>();
        }

        public class DepartmentDataVM
        {
            public int Id { get; set; }
            public int PoleInfrastructureModelId { get; set; }
            
            [StringLength(100)]
            public string DepartmentName { get; set; } = "";
            
            // For file uploads (not stored in DB)
            public List<IFormFile> Images { get; set; } = new List<IFormFile>();
            
            // Stored image paths (stored in DB as comma-separated or JSON)
            [StringLength(4000)]
            public string ImagePaths { get; set; } = "";
            
            [StringLength(2000)]
            public string Remarks { get; set; } = "";
        }

        public class GantryVM
        {
            public int Id { get; set; }
            public int PoleInfrastructureModelId { get; set; }
            
            public int Quantity { get; set; } = 0;
            
            // For file uploads (not stored in DB)
            public List<IFormFile> Images { get; set; } = new List<IFormFile>();
            
            // Stored image paths (stored in DB as comma-separated or JSON)
            [StringLength(4000)]
            public string ImagePaths { get; set; } = "";
            
            [StringLength(2000)]
            public string Remarks { get; set; } = "";
        }

        public class PoleInfrastructureModel
        {
            public int Id { get; set; }
            public int SurveyId { get; set; }
            
            // Pole types loaded from database (DeviceModules > Pole Infrastructure > Devices)
            public List<string> PoleTypes { get; set; } = new();
            
            // Existing poles counts
            [Display(Name = "Iron Pole Count")]
            public int IronPoleCount { get; set; } = 0;
            
            public int ConcretePoleCount { get; set; } = 0;
            
            public int TelecomPoleCount { get; set; } = 0;

            // Existing poles images and remarks (uploaded files)
            public List<IFormFile> ExistingPoleImages { get; set; } = new List<IFormFile>();
            
            // Stored image paths for existing poles
            [StringLength(4000)]
            public string ExistingPoleImagePaths { get; set; } = "";
            
            [StringLength(2000)]
            public string ExistingPoleRemarks { get; set; } = "";

            // New poles by type
            public List<PoleVM> SurveillancePoles { get; set; } = new List<PoleVM>();
            public List<PoleVM> ALPRPoles { get; set; } = new List<PoleVM>();
            public List<PoleVM> TrafficPoles { get; set; } = new List<PoleVM>();

            // Department image/remarks for each type
            public DepartmentDataVM SurveillanceDept { get; set; } = new DepartmentDataVM();
            public DepartmentDataVM ALPRDept { get; set; } = new DepartmentDataVM();
            public DepartmentDataVM TrafficDept { get; set; } = new DepartmentDataVM();

            // Gantry
            public GantryVM Gantry { get; set; } = new GantryVM();

            // Common fields
            [StringLength(100)]
            public string Distance { get; set; } = "";
            
            // "yes"/"no"
            [StringLength(10)]
            public string PermissionRequired { get; set; } = "";
            
            public DateTime CreatedDate { get; set; } = DateTime.Now;
            public DateTime? ModifiedDate { get; set; }
            
            [StringLength(50)]
            public string CreatedBy { get; set; } = string.Empty;
            
            [StringLength(50)]
            public string ModifiedBy { get; set; } = string.Empty;
            
            public bool IsActive { get; set; } = true;
        }
}
