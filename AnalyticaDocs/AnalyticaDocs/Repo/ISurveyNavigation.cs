using Microsoft.AspNetCore.Mvc;

namespace AnalyticaDocs.Repo
{
    public interface ISurveyNavigation
    {
        string GetNextFormRoute(string currentForm);
        string GetPreviousFormRoute(string currentForm);
        bool HasNext(string currentForm);
        bool HasPrevious(string currentForm);
        int GetFormIndex(string currentForm);
        int GetTotalForms();
    }
}
