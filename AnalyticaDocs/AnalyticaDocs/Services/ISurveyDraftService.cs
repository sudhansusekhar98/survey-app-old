using AnalyticaDocs.Models;

namespace AnalyticaDocs.Services
{
    public interface ISurveyDraftService
    {
        Task<bool> SaveDraftAsync(int surveyId, string pageName, object data, string userId);
        Task<T?> LoadDraftAsync<T>(int surveyId, string pageName, string userId) where T : class;
        Task<string?> LoadDraftJsonAsync(int surveyId, string pageName, string userId);
        Task<bool> DeleteDraftAsync(int surveyId, string pageName, string userId);
        Task<List<SurveyDraft>> GetAllDraftsAsync(int surveyId, string userId);
        Task<bool> FinalizeDraftAsync(int surveyId, string userId);
        Task<bool> HasDraftAsync(int surveyId, string pageName, string userId);
        
        // Image handling
        Task<bool> SaveImageAsync(int surveyId, string pageName, IFormFile image, string uploadedBy);
        Task<List<SurveyImage>> GetImagesAsync(int surveyId, string pageName);
        Task<bool> DeleteImageAsync(int imageId, string userId);
        Task<SurveyImage?> GetImageAsync(int imageId);
        
        // Page completion tracking
        Task<bool> MarkPageCompletedAsync(int surveyId, string pageName, string userId);
        Task<bool> IsPageCompletedAsync(int surveyId, string pageName, string userId);
        Task<List<SurveyCompletionStatus>> GetCompletionStatusAsync(int surveyId, string userId);
        
        // Audit logging
        Task LogActionAsync(int surveyId, string action, string description, string userId, string ipAddress, string userAgent);
    }
}