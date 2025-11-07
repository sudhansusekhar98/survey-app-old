using AnalyticaDocs.Models.DeviceModulesModel;
using AnalyticaDocs.Repo;
using AnalyticaDocs.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AnalyticaDocs.Controllers
{
    public class DevicesController : Controller
    {
        private readonly ICommonUtil _util;
        private readonly IDevices _devicesRepo;
        private readonly IDeviceModules _deviceModulesRepo;

        public DevicesController(ICommonUtil util, IDevices devicesRepo, IDeviceModules deviceModulesRepo)
        {
            _util = util;
            _devicesRepo = devicesRepo;
            _deviceModulesRepo = deviceModulesRepo;
        }

        // GET: Devices
        public IActionResult Index(int? moduleId)
        {
            // Only allow Admin (role 101)
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            try
            {
                // Get all devices or filtered by module
                var devices = moduleId.HasValue 
                    ? _devicesRepo.GetDevicesByModuleId(moduleId.Value)
                    : _devicesRepo.GetAllDevices();

                var viewModel = new DeviceManagementViewModel
                {
                    AllDevices = devices.Select(d => new DeviceListItem
                    {
                        Id = d.Id,
                        DeviceModuleId = d.DeviceModuleId,
                        DeviceModuleName = d.DeviceModuleName ?? string.Empty,
                        DeviceName = d.DeviceName,
                        DeviceCode = d.DeviceCode,
                        Description = d.Description,
                        IsActive = d.IsActive,
                        DisplayOrder = d.DisplayOrder,
                        CreatedDate = d.CreatedDate,
                        CreatedBy = d.CreatedBy
                    }).ToList(),
                    TotalActiveDevices = devices.Count(d => d.IsActive),
                    TotalInactiveDevices = devices.Count(d => !d.IsActive),
                    SelectedModuleId = moduleId,
                    AvailableModules = _deviceModulesRepo.GetModulesForDropdown()
                };

                viewModel.TotalDevices = viewModel.AllDevices.Count;

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading devices: {ex.Message}";
                return View(new DeviceManagementViewModel());
            }
        }

        // AJAX: Get Devices by Module Id
        [HttpGet]
        public JsonResult GetDevicesByModule(int moduleId)
        {
            try
            {
                var devices = _devicesRepo.GetDevicesForDropdown(moduleId);
                return Json(new { success = true, data = devices });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Devices/Create
        public IActionResult Create()
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            var viewModel = new DeviceCRUDViewModel
            {
                AvailableModules = _deviceModulesRepo.GetModulesForDropdown()
            };

            return View(viewModel);
        }

        // POST: Devices/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DeviceCRUDViewModel model)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            if (!ModelState.IsValid)
            {
                model.AvailableModules = _deviceModulesRepo.GetModulesForDropdown();
                return View(model);
            }

            try
            {
                var currentUser = HttpContext.Session.GetString("UserEmail") ?? "Admin";
                
                var device = new DeviceModel
                {
                    DeviceModuleId = model.DeviceModuleId,
                    DeviceName = model.DeviceName,
                    DeviceCode = model.DeviceCode,
                    Description = model.Description,
                    Specifications = model.Specifications,
                    IsActive = model.IsActive,
                    DisplayOrder = model.DisplayOrder,
                    CreatedBy = currentUser
                };
                
                bool success = _devicesRepo.AddDevice(device);
                
                if (success)
                {
                    TempData["Success"] = "Device created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Failed to create device.";
                    model.AvailableModules = _deviceModulesRepo.GetModulesForDropdown();
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating device: {ex.Message}";
                model.AvailableModules = _deviceModulesRepo.GetModulesForDropdown();
                return View(model);
            }
        }

        // GET: Devices/Edit/5
        public IActionResult Edit(int id)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            try
            {
                var device = _devicesRepo.GetDeviceById(id);
                if (device == null)
                {
                    TempData["Error"] = "Device not found!";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = new DeviceCRUDViewModel
                {
                    Id = device.Id,
                    DeviceModuleId = device.DeviceModuleId,
                    DeviceName = device.DeviceName,
                    DeviceCode = device.DeviceCode,
                    Description = device.Description,
                    Specifications = device.Specifications,
                    IsActive = device.IsActive,
                    DisplayOrder = device.DisplayOrder,
                    AvailableModules = _deviceModulesRepo.GetModulesForDropdown()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading device: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Devices/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DeviceCRUDViewModel model)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            if (id != model.Id)
            {
                TempData["Error"] = "Invalid device ID!";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                model.AvailableModules = _deviceModulesRepo.GetModulesForDropdown();
                return View(model);
            }

            try
            {
                var currentUser = HttpContext.Session.GetString("UserEmail") ?? "Admin";
                
                var device = new DeviceModel
                {
                    Id = model.Id,
                    DeviceModuleId = model.DeviceModuleId,
                    DeviceName = model.DeviceName,
                    DeviceCode = model.DeviceCode,
                    Description = model.Description,
                    Specifications = model.Specifications,
                    IsActive = model.IsActive,
                    DisplayOrder = model.DisplayOrder,
                    ModifiedBy = currentUser
                };
                
                bool success = _devicesRepo.UpdateDevice(device);
                
                if (success)
                {
                    TempData["Success"] = "Device updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Failed to update device.";
                    model.AvailableModules = _deviceModulesRepo.GetModulesForDropdown();
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating device: {ex.Message}";
                model.AvailableModules = _deviceModulesRepo.GetModulesForDropdown();
                return View(model);
            }
        }

        // GET: Devices/Delete/5
        public IActionResult Delete(int id)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            try
            {
                var device = _devicesRepo.GetDeviceById(id);
                if (device == null)
                {
                    TempData["Error"] = "Device not found!";
                    return RedirectToAction(nameof(Index));
                }

                return View(device);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading device: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Devices/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            try
            {
                var currentUser = HttpContext.Session.GetString("UserEmail") ?? "Admin";
                
                bool success = _devicesRepo.DeleteDevice(id, currentUser);
                
                if (success)
                {
                    TempData["Success"] = "Device deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to delete device.";
                }
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting device: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Devices/Details/5
        public IActionResult Details(int id)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            try
            {
                var device = _devicesRepo.GetDeviceById(id);
                if (device == null)
                {
                    TempData["Error"] = "Device not found!";
                    return RedirectToAction(nameof(Index));
                }

                return View(device);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading device: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
