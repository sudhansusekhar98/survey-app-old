
using AnalyticaDocs.Models.SurveyorFormModels;

namespace AnalyticaDocs.Models
{
    public class SurveyWizardViewModel
    {
        public GeneralInfoSurveyorFormModel GeneralInfo { get; set; }
        public CableModel Cable { get; set; }
        public CameraModel Camera { get; set; }
        public DeviceModuleSelectorModels DeviceModuleSelector { get; set; }
        public ImplementationTypeModel ImplementationType { get; set; }
        public NetworkSwitchModel NetworkSwitch { get; set; }
        public PatchPanelModel PatchPanel { get; set; }
        public PoleInfrastructureModel PoleInfrastructure { get; set; }
        public RackModel Rack { get; set; }
        public SublocationModel Sublocation { get; set; }
        public SubLocationSelectorSurveyorFormModel SubLocationSelector { get; set; }
        public TrafficAvailabilityModel TrafficAvailability { get; set; }
        public TransceiverModel Transceiver { get; set; }
        public UPSModel UPS { get; set; }
        public AnnouncementsModel Announcements { get; set; }

        public SurveyWizardViewModel()
        {
            GeneralInfo = new GeneralInfoSurveyorFormModel();
            Cable = new CableModel();
            Camera = new CameraModel();
            DeviceModuleSelector = new DeviceModuleSelectorModels();
            ImplementationType = new ImplementationTypeModel();
            NetworkSwitch = new NetworkSwitchModel();
            PatchPanel = new PatchPanelModel();
            PoleInfrastructure = new PoleInfrastructureModel();
            Rack = new RackModel();
            Sublocation = new SublocationModel();
            SubLocationSelector = new SubLocationSelectorSurveyorFormModel();
            TrafficAvailability = new TrafficAvailabilityModel();
            Transceiver = new TransceiverModel();
            UPS = new UPSModel();
            Announcements = new AnnouncementsModel();
        }
    }
}
