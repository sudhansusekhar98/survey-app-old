using AnalyticaDocs.Models;
using System.Data;
using System.Threading.Tasks;

namespace AnalyticaDocs.Repo
{
    public interface ISurveyTracking
    {
        Task<(int SurveyId, string SurveyNumber)> CreateOrGetSurveyAsync(string createdBy);
        Task<(int SurveyId, string SurveyNumber)> CreateOrGetSurveyAsync(string createdBy, bool forceNew);
        Task UpdateSurveyStepAsync(int surveyId, int stepNumber, string stepName, string? formData = null);
        Task<DashboardStatsModel> GetDashboardStatsAsync(string userId, string userRole);
        Task<SurveyModel?> GetSurveyByIdAsync(int surveyId);
        Task DeleteSurveyAsync(int surveyId);
        Task<(int SurveyId, string SurveyNumber)> CreateNewSurvey(string createdBy);
        Task CompleteSurvey(int surveyId);
        Task<DataSet> GetSurveyReportData(int surveyId);
    }
}
