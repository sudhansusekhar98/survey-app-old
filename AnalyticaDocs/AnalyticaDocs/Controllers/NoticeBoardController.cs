using AnalyticaDocs.Models;
using AnalyticaDocs.Repo;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AnalyticaDocs.Controllers
{
    public class NoticeBoardController : Controller
    {
        private readonly INoticeBoard _noticeBoardRepo;

        public NoticeBoardController()
        {
            _noticeBoardRepo = new NoticeBoardRepo();
        }

        // GET: NoticeBoard
        public async Task<IActionResult> Index()
        {
            // Check if user is admin or super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100" && userRole != "101")
            {
                TempData["ErrorMessage"] = "Access denied. Only admins can manage notice board.";
                return RedirectToAction("Index", "Home");
            }

            var notices = await _noticeBoardRepo.GetAllNotices();
            return View(notices);
        }

        // GET: NoticeBoard/Create
        public IActionResult Create()
        {
            // Check if user is admin or super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100" && userRole != "101")
            {
                TempData["ErrorMessage"] = "Access denied. Only admins can create notices.";
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: NoticeBoard/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NoticeBoardModel notice)
        {
            try
            {
                var userRole = HttpContext.Session.GetString("RoleId");
                if (userRole != "100" && userRole != "101")
                {
                    TempData["ErrorMessage"] = "Access denied.";
                    return RedirectToAction("Index", "Home");
                }

                if (ModelState.IsValid)
                {
                    notice.CreatedBy = HttpContext.Session.GetString("UserName") ?? "Admin";
                    notice.CreatedByUserID = Convert.ToInt32(HttpContext.Session.GetString("UserID") ?? "0");
                    
                    var noticeID = await _noticeBoardRepo.InsertNotice(notice);
                    
                    if (noticeID > 0)
                    {
                        TempData["SuccessMessage"] = "Notice created successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Failed to create notice.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }

            return View(notice);
        }

        // GET: NoticeBoard/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100" && userRole != "101")
            {
                TempData["ErrorMessage"] = "Access denied.";
                return RedirectToAction("Index", "Home");
            }

            var notice = await _noticeBoardRepo.GetNoticeByID(id);
            if (notice == null)
            {
                TempData["ErrorMessage"] = "Notice not found.";
                return RedirectToAction(nameof(Index));
            }

            // Check if current user is the creator
            var currentUserID = Convert.ToInt32(HttpContext.Session.GetString("UserID") ?? "0");
            if (notice.CreatedByUserID != currentUserID)
            {
                TempData["ErrorMessage"] = "You can only edit notices created by you.";
                return RedirectToAction(nameof(Index));
            }

            return View(notice);
        }

        // POST: NoticeBoard/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NoticeBoardModel notice)
        {
            try
            {
                var userRole = HttpContext.Session.GetString("RoleId");
                if (userRole != "100" && userRole != "101")
                {
                    TempData["ErrorMessage"] = "Access denied.";
                    return RedirectToAction("Index", "Home");
                }

                if (id != notice.NoticeID)
                {
                    TempData["ErrorMessage"] = "Invalid notice ID.";
                    return RedirectToAction(nameof(Index));
                }

                if (ModelState.IsValid)
                {
                    var currentUserID = Convert.ToInt32(HttpContext.Session.GetString("UserID") ?? "0");
                    notice.LastModifiedBy = HttpContext.Session.GetString("UserName") ?? "Admin";

                    var result = await _noticeBoardRepo.UpdateNotice(notice, currentUserID);
                    
                    if (result.Success)
                    {
                        TempData["SuccessMessage"] = "Notice updated successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["ErrorMessage"] = result.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }

            return View(notice);
        }

        // POST: NoticeBoard/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userRole = HttpContext.Session.GetString("RoleId");
                if (userRole != "100" && userRole != "101")
                {
                    return Json(new { success = false, message = "Access denied." });
                }

                var currentUserID = Convert.ToInt32(HttpContext.Session.GetString("UserID") ?? "0");
                var result = await _noticeBoardRepo.DeleteNotice(id, currentUserID);

                if (result.Success)
                {
                    return Json(new { success = true, message = result.Message });
                }
                else
                {
                    return Json(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: NoticeBoard/ViewAll (For all users)
        public async Task<IActionResult> ViewAll()
        {
            var notices = await _noticeBoardRepo.GetActiveNotices();
            return View(notices);
        }
    }
}
