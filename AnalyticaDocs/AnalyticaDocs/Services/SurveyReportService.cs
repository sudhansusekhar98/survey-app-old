using OfficeOpenXml;
using System.Data;
using System.Threading.Tasks;

namespace AnalyticaDocs.Services
{
    public class SurveyReportService : ISurveyReportService
    {
        public async Task<byte[]> GenerateExcelReport(DataSet dataSet)
        {
            using (var package = new ExcelPackage())
            {
                foreach (DataTable table in dataSet.Tables)
                {
                    var worksheet = package.Workbook.Worksheets.Add(table.TableName);
                    worksheet.Cells["A1"].LoadFromDataTable(table, true);
                }

                return await package.GetAsByteArrayAsync();
            }
        }

        public async Task<byte[]> GenerateExcelReportAsync(int surveyId, string userId)
        {
            // TODO: Implement the logic to generate the Excel report
            return await Task.FromResult(new byte[0]);
        }

        public async Task<string> GenerateHtmlPreviewAsync(int surveyId, string userId)
        {
            // TODO: Implement the logic to generate the HTML preview
            return await Task.FromResult("<html><body><h1>HTML Preview</h1></body></html>");
        }
    }
}
