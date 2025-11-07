using System;
using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    public class GeneralInfoSurveyorFormModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        [Required]
        [Display(Name = "Date of Survey")]
        public DateTime? DateOfSurvey { get; set; } 

        // Project Information Fields
        [Required]
        [Display(Name = "Project Name")]
        [StringLength(300)]
        public string ProjectName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Client/Project Contact Name")]
        [StringLength(200)]
        public string ClientContactName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Client Contact Number")]
        [StringLength(20)]
        [RegularExpression(@"^[\d\-\+\(\)\s]+$", ErrorMessage = "Please enter a valid phone number")]
        public string ClientContactNumber { get; set; } = string.Empty;

        [Display(Name = "Client Email")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string ClientEmail { get; set; } = string.Empty;

        [Display(Name = "Project Reference Number")]
        [StringLength(100)]
        public string ProjectReferenceNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Survey Team Name")]
        [StringLength(200)]
        public string SurveyTeamName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Survey Team Contact")]
        [StringLength(50)]
        public string SurveyTeamContact { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Implementation Agency Name")]
        [StringLength(200)]
        public string ImplementationAgencyName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Location / Site Name")]
        [StringLength(300)]
        public string LocationSiteName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "City / District")]
        [StringLength(100)]
        public string CityDistrict { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Zone / Sector / Ward Number")]
        [StringLength(100)]
        public string ZoneSectorWardNumber { get; set; } = string.Empty;
        
        [Required]
        [Display(Name = "Scope of Work")]
        [StringLength(1000)]
        public string ScopeOfWork { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Latitude { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Longitude { get; set; } = string.Empty;

        [StringLength(500)]
        public string MapMarking { get; set; } = string.Empty;

        // For messages
        [StringLength(500)]
        public string GpsMessage { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string GpsMessageColor { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string ModifiedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}

