using System;
using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models
{
    public class NoticeBoardModel
    {
        public int NoticeID { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Notice type is required")]
        public string NoticeType { get; set; } = "info"; // info, warning, success, primary, danger

        public int Priority { get; set; } = 0; // 0=Normal, 1=Medium, 2=High

        public bool IsActive { get; set; } = true;

        public string CreatedBy { get; set; } = string.Empty;

        public int CreatedByUserID { get; set; }

        public DateTime CreatedDate { get; set; }

        public string? LastModifiedBy { get; set; }

        public DateTime? LastModifiedDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        // Helper properties
        public string TimeAgo
        {
            get
            {
                var timeSpan = DateTime.Now - CreatedDate;
                if (timeSpan.TotalMinutes < 1)
                    return "Just now";
                if (timeSpan.TotalMinutes < 60)
                    return $"{(int)timeSpan.TotalMinutes} minute{((int)timeSpan.TotalMinutes != 1 ? "s" : "")} ago";
                if (timeSpan.TotalHours < 24)
                    return $"{(int)timeSpan.TotalHours} hour{((int)timeSpan.TotalHours != 1 ? "s" : "")} ago";
                if (timeSpan.TotalDays < 7)
                    return $"{(int)timeSpan.TotalDays} day{((int)timeSpan.TotalDays != 1 ? "s" : "")} ago";
                if (timeSpan.TotalDays < 30)
                    return $"{(int)(timeSpan.TotalDays / 7)} week{((int)(timeSpan.TotalDays / 7) != 1 ? "s" : "")} ago";
                return CreatedDate.ToString("MMM dd, yyyy");
            }
        }

        public string PriorityText
        {
            get
            {
                return Priority switch
                {
                    2 => "High",
                    1 => "Medium",
                    _ => "Normal"
                };
            }
        }

        public string IconClass
        {
            get
            {
                return NoticeType.ToLower() switch
                {
                    "warning" => "bi-exclamation-triangle-fill",
                    "success" => "bi-check-circle-fill",
                    "primary" => "bi-calendar-event-fill",
                    "danger" => "bi-x-circle-fill",
                    _ => "bi-info-circle-fill"
                };
            }
        }
    }

    public class NoticeOperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
