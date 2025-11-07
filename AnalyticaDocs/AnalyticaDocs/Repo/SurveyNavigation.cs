using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AnalyticaDocs.Repo
{
    public class SurveyNavigation : ISurveyNavigation
    {
        // Define the order of surveyor forms
        private readonly List<SurveyFormRoute> _formSequence = new List<SurveyFormRoute>
        {
            new SurveyFormRoute { FormName = "ImplementationType", Controller = "ImplementationType", Action = "Index" },
            new SurveyFormRoute { FormName = "GeneralInfo", Controller = "GeneralInfoSurveyor", Action = "GeneralInfoSurveyorForm" },
            new SurveyFormRoute { FormName = "DeviceModuleSelector", Controller = "DeviceModuleSelector", Action = "Index" },
            new SurveyFormRoute { FormName = "SubLocation", Controller = "SubLocationSelectorSurveyorForm", Action = "SubLocationSelectorSurveyorForm" },
            new SurveyFormRoute { FormName = "PoleInfrastructure", Controller = "PoleInfrastructure", Action = "Index" },
            new SurveyFormRoute { FormName = "Camera", Controller = "Camera", Action = "Index" },
            new SurveyFormRoute { FormName = "Announcements", Controller = "Announcements", Action = "Index" },
            new SurveyFormRoute { FormName = "NetworkSwitch", Controller = "NetworkSwitch", Action = "Index" },
            new SurveyFormRoute { FormName = "Transceiver", Controller = "Transceiver", Action = "Index" },
            new SurveyFormRoute { FormName = "PatchPanel", Controller = "PatchPanel", Action = "Index" },
            new SurveyFormRoute { FormName = "Rack", Controller = "Rack", Action = "Index" },
            new SurveyFormRoute { FormName = "UPS", Controller = "UPS", Action = "Index" },
            new SurveyFormRoute { FormName = "TrafficAvailability", Controller = "TrafficAvailability", Action = "Index" },
            new SurveyFormRoute { FormName = "Cable", Controller = "Cable", Action = "Index" }
        };

        public string GetNextFormRoute(string currentForm)
        {
            var currentIndex = GetFormIndex(currentForm);
            if (currentIndex >= 0 && currentIndex < _formSequence.Count - 1)
            {
                var nextForm = _formSequence[currentIndex + 1];
                return $"/{nextForm.Controller}/{nextForm.Action}";
            }
            return string.Empty;
        }

        public string GetPreviousFormRoute(string currentForm)
        {
            var currentIndex = GetFormIndex(currentForm);
            if (currentIndex > 0)
            {
                var prevForm = _formSequence[currentIndex - 1];
                return $"/{prevForm.Controller}/{prevForm.Action}";
            }
            return string.Empty;
        }

        public bool HasNext(string currentForm)
        {
            var currentIndex = GetFormIndex(currentForm);
            return currentIndex >= 0 && currentIndex < _formSequence.Count - 1;
        }

        public bool HasPrevious(string currentForm)
        {
            var currentIndex = GetFormIndex(currentForm);
            return currentIndex > 0;
        }

        public int GetFormIndex(string currentForm)
        {
            return _formSequence.FindIndex(f => f.FormName.Equals(currentForm, StringComparison.OrdinalIgnoreCase));
        }

        public int GetTotalForms()
        {
            return _formSequence.Count;
        }
    }

    public class SurveyFormRoute
    {
        public string FormName { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
    }
}
