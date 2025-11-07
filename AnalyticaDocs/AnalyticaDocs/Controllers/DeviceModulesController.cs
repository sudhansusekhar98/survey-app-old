using AnalyticaDocs.Models.DeviceModulesModel;
using AnalyticaDocs.Repo;
using AnalyticaDocs.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AnalyticaDocs.Controllers
{
    public class DeviceModulesController : Controller
    {
        private readonly ICommonUtil _util;
        private readonly IDeviceModules _deviceModulesRepo;

        public DeviceModulesController(ICommonUtil util, IDeviceModules deviceModulesRepo)
        {
            _util = util;
            _deviceModulesRepo = deviceModulesRepo;
        }

        // GET: DeviceModules
        public IActionResult Index()
        {
            // Allow Super Admin (100) and Admin (101)
            var result = _util.CheckAuthorization(this, "100", "101");
            if (result != null) return result;

            // Get all modules from database
            var modules = _deviceModulesRepo.GetAllModules();
            
            var viewModel = new DeviceModuleManagementViewModel
            {
                AllModules = modules.Select(m => new DeviceModuleListItem
                {
                    Id = m.Id,
                    ModuleName = m.ModuleName,
                    Description = m.Description,
                    IsActive = m.IsActive,
                    CreatedDate = m.CreatedDate,
                    CreatedBy = m.CreatedBy
                }).ToList(),
                TotalActiveModules = modules.Count(m => m.IsActive),
                TotalInactiveModules = modules.Count(m => !m.IsActive)
            };

            return View(viewModel);
        }

        // GET: DeviceModules/Create
        public IActionResult Create()
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            return View(new DeviceModuleCRUDViewModel());
        }

        // POST: DeviceModules/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DeviceModuleCRUDViewModel model)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Get current user from session
                var currentUser = HttpContext.Session.GetString("UserEmail") ?? "Admin";
                
                // Create device module entity
                var deviceModule = new DeviceModuleModel
                {
                    ModuleName = model.ModuleName,
                    Description = model.Description,
                    IsActive = model.IsActive,
                    CreatedBy = currentUser
                };
                
                // Save to database
                bool success = _deviceModulesRepo.AddModule(deviceModule);
                
                if (success)
                {
                    TempData["Success"] = "Device module created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Failed to create device module.";
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating module: {ex.Message}";
                return View(model);
            }
        }

        // GET: DeviceModules/Edit/5
        public IActionResult Edit(int id)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            try
            {
                // Get from database
                var module = _deviceModulesRepo.GetModuleById(id);
                if (module == null)
                {
                    TempData["Error"] = "Module not found!";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = new DeviceModuleCRUDViewModel
                {
                    Id = module.Id,
                    ModuleName = module.ModuleName,
                    Description = module.Description,
                    IsActive = module.IsActive
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading module: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: DeviceModules/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DeviceModuleCRUDViewModel model)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            if (id != model.Id)
            {
                TempData["Error"] = "Invalid module ID!";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Get current user from session
                var currentUser = HttpContext.Session.GetString("UserEmail") ?? "Admin";
                
                // Update device module
                var deviceModule = new DeviceModuleModel
                {
                    Id = model.Id,
                    ModuleName = model.ModuleName,
                    Description = model.Description,
                    IsActive = model.IsActive,
                    ModifiedBy = currentUser
                };
                
                bool success = _deviceModulesRepo.UpdateModule(deviceModule);
                
                if (success)
                {
                    TempData["Success"] = "Device module updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Failed to update device module.";
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating module: {ex.Message}";
                return View(model);
            }
        }

        // GET: DeviceModules/Delete/5
        public IActionResult Delete(int id)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            try
            {
                // Get from database
                var module = _deviceModulesRepo.GetModuleById(id);
                if (module == null)
                {
                    TempData["Error"] = "Module not found!";
                    return RedirectToAction(nameof(Index));
                }

                return View(module);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading module: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: DeviceModules/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            try
            {
                // Get current user from session
                var currentUser = HttpContext.Session.GetString("UserEmail") ?? "Admin";
                
                // Soft delete in database
                bool success = _deviceModulesRepo.DeleteModule(id, currentUser);
                
                if (success)
                {
                    TempData["Success"] = "Device module deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to delete device module.";
                }
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting module: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: DeviceModules/Details/5
        public IActionResult Details(int id)
        {
            var result = _util.CheckAuthorization(this, "101");
            if (result != null) return result;

            try
            {
                // Get from database
                var module = _deviceModulesRepo.GetModuleById(id);
                if (module == null)
                {
                    TempData["Error"] = "Module not found!";
                    return RedirectToAction(nameof(Index));
                }

                return View(module);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading module: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
