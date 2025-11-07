using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnalyticaDocs.Models
{
    public class SurveyDraft
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int SurveyId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string PageName { get; set; } = string.Empty;
        
        [Required]
        public string DataJson { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string UserId { get; set; } = string.Empty;
        
        public DateTime LastUpdated { get; set; } = DateTime.Now;
        
        public bool IsFinalized { get; set; } = false;
        
        // Navigation properties
        [ForeignKey("SurveyId")]
        public virtual SurveyModel? Survey { get; set; }
    }
    
    public class SurveyImage
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int SurveyId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string PageName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string OriginalFileName { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string ContentType { get; set; } = string.Empty;
        
        public long FileSize { get; set; }
        
        [StringLength(50)]
        public string UploadedBy { get; set; } = string.Empty;
        
        public DateTime UploadedAt { get; set; } = DateTime.Now;
        
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        [ForeignKey("SurveyId")]
        public virtual SurveyModel? Survey { get; set; }
    }
    
    public class SurveyAuditLog
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int SurveyId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Action { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string PageName { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string UserId { get; set; } = string.Empty;
        
        public DateTime Timestamp { get; set; } = DateTime.Now;
        
        [StringLength(100)]
        public string IpAddress { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string UserAgent { get; set; } = string.Empty;
        
        // Navigation properties
        [ForeignKey("SurveyId")]
        public virtual SurveyModel? Survey { get; set; }
    }
    
    public class SurveyCompletionStatus
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int SurveyId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string PageName { get; set; } = string.Empty;
        
        public bool IsCompleted { get; set; } = false;
        
        public DateTime? CompletedAt { get; set; }
        
        [StringLength(50)]
        public string CompletedBy { get; set; } = string.Empty;
        
        public int Order { get; set; } = 0;
        
        // Navigation properties
        [ForeignKey("SurveyId")]
        public virtual SurveyModel? Survey { get; set; }
    }
}