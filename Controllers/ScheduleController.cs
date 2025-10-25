using MediCare.Data;
using MediCare.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class ScheduleController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ScheduleController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Schedule/Index or /Schedule
        // This is the main page to view the schedule.
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserID == userId);

            var schedule = await _context.Schedules
                .Where(s => s.DoctorID == doctor.DoctorID)
                .OrderBy(s => s.DayOfWeek)
                .ToListAsync();

            return View(schedule);
        }

        // GET: /Schedule/Add
        // Shows the form to add a new availability slot.
        public IActionResult Add()
        {
            return View();
        }

        // POST: /Schedule/Add
        // Processes the form submission.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([Bind("DayOfWeek,StartTime,EndTime")] Schedule schedule)
        {
            var userId = _userManager.GetUserId(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserID == userId);

            schedule.DoctorID = doctor.DoctorID;

            // 🎯 FIX: Remove both the foreign key AND the navigation property from validation.
            ModelState.Remove("DoctorID");
            ModelState.Remove("Doctor");   // <-- This is the new, crucial line

            if (ModelState.IsValid)
            {
                _context.Add(schedule);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(schedule);
        }

        // GET: /Schedule/Delete/5
        // Shows the confirmation page for deleting a schedule slot.
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var schedule = await _context.Schedules.FirstOrDefaultAsync(s => s.ScheduleID == id);
            if (schedule == null) return NotFound();

            return View(schedule);
        }

        // POST: /Schedule/Delete/5
        // Performs the actual deletion.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var schedule = await _context.Schedules.FindAsync(id);
            _context.Schedules.Remove(schedule);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}