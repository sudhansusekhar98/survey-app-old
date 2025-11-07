using System.Data;
using System.Threading.Tasks;

namespace AnalyticaDocs.Services
{
    public interface ISurveyReportService
    {
        Task<byte[]> GenerateExcelReport(DataSet dataSet);
        Task<byte[]> GenerateExcelReportAsync(int surveyId, string userId);
        Task<string> GenerateHtmlPreviewAsync(int surveyId, string userId);
    }
}
