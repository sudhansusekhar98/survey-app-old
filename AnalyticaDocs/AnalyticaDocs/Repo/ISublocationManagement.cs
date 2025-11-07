using AnalyticaDocs.Models.SurveyorFormModels;

namespace AnalyticaDocs.Repo
{
    /// <summary>
    /// Interface for Sublocation Management Repository
    /// </summary>
    public interface ISublocationManagement
    {
        // Sublocation Operations
        Task<(int SublocationId, string SublocationNumber)> CreateSublocationAsync(
            int surveyId, string sublocationName, string? description, 
            string? locationDetails, string createdBy);
        
        Task<bool> UpdateSublocationAsync(SublocationModel sublocation);
        Task<bool> CompleteSublocationAsync(int sublocationId);
        Task<bool> DeleteSublocationAsync(int sublocationId);
        
        // Sublocation Retrieval
        Task<SublocationModel?> GetSublocationByIdAsync(int sublocationId);
        Task<List<SublocationModel>> GetSublocationsBySurveyIdAsync(int surveyId);
        Task<SublocationListViewModel> GetSublocationListViewModelAsync(int surveyId);
        
        // Device Operations in Sublocations
        Task<bool> AddDeviceToSublocationAsync(int sublocationId, int deviceId, 
            int deviceModuleId, string deviceName, string deviceCategory, string createdBy);
        
        Task<bool> UpdateDeviceDataAsync(int deviceDataId, string formData);
        Task<bool> CompleteDeviceAsync(int deviceDataId);
        Task<bool> RemoveDeviceFromSublocationAsync(int deviceDataId);
        
        // Device Retrieval
        Task<List<SurveyDeviceDataModel>> GetDevicesBySublocationIdAsync(int sublocationId);
        Task<List<DeviceSelectionModel>> GetAvailableDevicesAsync();
        Task<List<DeviceModuleGroupModel>> GetDeviceModuleGroupsAsync();
        
        // Workflow Management
        Task<bool> InitializeSurveyWorkflowAsync(int surveyId);
        Task<bool> CompleteWorkflowStepAsync(int surveyId, int stepNumber, 
            string stepName, string? formData = null, int? sublocationId = null);
        
        Task<List<SurveyWorkflowStepModel>> GetWorkflowStepsAsync(int surveyId);
        Task<SurveyWorkflowStepModel?> GetNextPendingStepAsync(int surveyId);
        
        // Survey Completion
        Task<SurveyCompletionViewModel> GetSurveyCompletionViewModelAsync(int surveyId);
        Task<bool> FinalizeSurveyAsync(int surveyId);
        
        // Statistics and Reports
        Task<Dictionary<string, object>> GetSurveyStatisticsAsync(int surveyId);
        Task<bool> GenerateExcelReportAsync(int surveyId, string filePath);
    }
}