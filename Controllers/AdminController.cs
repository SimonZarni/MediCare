//using MediCare.Data;
//using MediCare.Models;
//using MediCare.ViewModels; // <-- Add this using statement
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;

//namespace MediCare.Controllers
//{
//    [Authorize(Roles = "Admin")]
//    public class AdminController : Controller
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly UserManager<IdentityUser> _userManager;

//        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
//        {
//            _context = context;
//            _userManager = userManager;
//        }

//        // GET: /Admin/Doctors
//        public async Task<IActionResult> Doctors()
//        {
//            var doctors = await _context.Doctors.Include(d => d.Specialty).ToListAsync();
//            return View(doctors);
//        }

//        // GET: /Admin/AddDoctor
//        public IActionResult AddDoctor()
//        {
//            ViewData["SpecialtyID"] = new SelectList(_context.Specialties, "SpecialtyID", "SpecialtyName");
//            return View(); // This now returns a view for the ViewModel
//        }

//        // POST: /Admin/AddDoctor
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        // The method now accepts the ViewModel instead of the Doctor model
//        public async Task<IActionResult> AddDoctor(AddDoctorViewModel model)
//        {
//            // First, check if the ViewModel is valid
//            if (ModelState.IsValid)
//            {
//                // Step 1: Create the IdentityUser
//                var user = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
//                var result = await _userManager.CreateAsync(user, model.Password);

//                if (result.Succeeded)
//                {
//                    // Step 2: Assign the "Doctor" role
//                    await _userManager.AddToRoleAsync(user, "Doctor");

//                    // Step 3: Create the Doctor object from the ViewModel data
//                    var doctor = new Doctor
//                    {
//                        UserID = user.Id,
//                        FirstName = model.FirstName,
//                        LastName = model.LastName,
//                        SpecialtyID = model.SpecialtyID,
//                        ConsultationFee = model.ConsultationFee
//                    };

//                    _context.Add(doctor);
//                    await _context.SaveChangesAsync();
//                    return RedirectToAction(nameof(Doctors));
//                }

//                // If user creation fails, add errors to the model state
//                foreach (var error in result.Errors)
//                {
//                    ModelState.AddModelError(string.Empty, error.Description);
//                }
//            }

//            // If we got this far, something failed, redisplay form
//            ViewData["SpecialtyID"] = new SelectList(_context.Specialties, "SpecialtyID", "SpecialtyName", model.SpecialtyID);
//            return View(model);
//        }

//        // GET: Admin/EditDoctor/5
//        // This action shows the form to edit an existing doctor
//        public async Task<IActionResult> EditDoctor(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            // Find the doctor in the database
//            var doctor = await _context.Doctors.FindAsync(id);
//            if (doctor == null)
//            {
//                return NotFound();
//            }

//            // Find the associated user account to get the email
//            var user = await _userManager.FindByIdAsync(doctor.UserID);

//            // Create the ViewModel and populate it with the doctor's current data
//            var model = new EditDoctorViewModel
//            {
//                DoctorID = doctor.DoctorID,
//                FirstName = doctor.FirstName,
//                LastName = doctor.LastName,
//                SpecialtyID = doctor.SpecialtyID,
//                ConsultationFee = doctor.ConsultationFee,
//                Email = user.Email // Get email from the user object
//            };

//            // Pass the list of specialties for the dropdown
//            ViewData["SpecialtyID"] = new SelectList(_context.Specialties, "SpecialtyID", "SpecialtyName", doctor.SpecialtyID);
//            return View(model);
//        }

//        // POST: Admin/EditDoctor/5
//        // This action handles the submission of the edit form
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> EditDoctor(int id, EditDoctorViewModel model)
//        {
//            if (id != model.DoctorID)
//            {
//                return NotFound();
//            }

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    // Find the original doctor record from the database
//                    var doctorToUpdate = await _context.Doctors.FindAsync(model.DoctorID);
//                    if (doctorToUpdate == null)
//                    {
//                        return NotFound();
//                    }

//                    // Update the doctor's properties with the values from the form
//                    doctorToUpdate.FirstName = model.FirstName;
//                    doctorToUpdate.LastName = model.LastName;
//                    doctorToUpdate.SpecialtyID = model.SpecialtyID;
//                    doctorToUpdate.ConsultationFee = model.ConsultationFee;

//                    _context.Update(doctorToUpdate);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    // Handle potential concurrency issues
//                    if (!_context.Doctors.Any(e => e.DoctorID == model.DoctorID))
//                    {
//                        return NotFound();
//                    }
//                    else
//                    {
//                        throw;
//                    }
//                }
//                return RedirectToAction(nameof(Doctors)); // Redirect to the list on success
//            }

//            // If the model is not valid, return to the form with the data
//            ViewData["SpecialtyID"] = new SelectList(_context.Specialties, "SpecialtyID", "SpecialtyName", model.SpecialtyID);
//            return View(model);
//        }

//        // GET: Admin/DoctorDetails/5
//        public async Task<IActionResult> DoctorDetails(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            // Find the doctor and include their specialty name
//            var doctor = await _context.Doctors
//                .Include(d => d.Specialty)
//                .FirstOrDefaultAsync(d => d.DoctorID == id);

//            if (doctor == null)
//            {
//                return NotFound();
//            }

//            // Find the associated user account to get the email
//            var user = await _userManager.FindByIdAsync(doctor.UserID);

//            // Create the ViewModel
//            var model = new DoctorDetailsViewModel
//            {
//                DoctorID = doctor.DoctorID,
//                FullName = $"{doctor.FirstName} {doctor.LastName}",
//                Specialty = doctor.Specialty.SpecialtyName,
//                ConsultationFee = doctor.ConsultationFee,
//                Email = user.Email
//            };

//            return View(model);
//        }

//        // GET: Admin/DeleteDoctor/5
//        // Shows a confirmation page before deleting a doctor.
//        public async Task<IActionResult> DeleteDoctor(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var doctor = await _context.Doctors
//                .Include(d => d.Specialty)
//                .FirstOrDefaultAsync(m => m.DoctorID == id);

//            if (doctor == null)
//            {
//                return NotFound();
//            }

//            return View(doctor);
//        }

//        // POST: Admin/DeleteDoctor/5
//        // Performs the actual deletion after confirmation.
//        [HttpPost, ActionName("DeleteDoctor")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteDoctorConfirmed(int id)
//        {
//            // Find the doctor profile
//            var doctor = await _context.Doctors.FindAsync(id);
//            if (doctor == null)
//            {
//                return RedirectToAction(nameof(Doctors));
//            }

//            // Find the associated user login
//            var user = await _userManager.FindByIdAsync(doctor.UserID);

//            try
//            {
//                // IMPORTANT: Must delete both the Doctor profile and the User login.
//                _context.Doctors.Remove(doctor);
//                await _context.SaveChangesAsync(); // First, save changes to the Doctors table.

//                if (user != null)
//                {
//                    await _userManager.DeleteAsync(user); // Then, delete the user account.
//                }

//                return RedirectToAction(nameof(Doctors));
//            }
//            catch (DbUpdateException /* ex */)
//            {
//                // This will catch errors if the doctor cannot be deleted due to existing
//                // appointments (because of the 'Restrict' rule in the DbContext).
//                // We can add a user-friendly error message to be displayed.
//                TempData["Error"] = "This doctor cannot be deleted because they are linked to existing appointments or records.";
//                return RedirectToAction(nameof(DeleteDoctor), new { id = id });
//            }
//        }

//        // GET: /Admin/Dashboard
//        public async Task<IActionResult> Dashboard()
//        {
//            var model = new AdminDashboardViewModel
//            {
//                TotalDoctors = await _context.Doctors.CountAsync(),
//                TotalPatients = await _context.Patients.CountAsync(),
//                TotalAppointments = await _context.Appointments.CountAsync(),
//                TotalRevenue = await _context.Payments.Where(p => p.Status == "Paid").SumAsync(p => p.Amount)
//            };

//            return View(model);
//        }
//    }
//}

using MediCare.Data;
using MediCare.Models;
using MediCare.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var model = new AdminDashboardViewModel
            {
                TotalDoctors = await _context.Doctors.CountAsync(),
                TotalPatients = await _context.Patients.CountAsync(),
                TotalAppointments = await _context.Appointments.CountAsync(),
                TotalRevenue = await _context.Payments.Where(p => p.Status == "Paid").SumAsync(p => p.Amount)
            };
            return View(model);
        }

        // GET: Doctors List
        public async Task<IActionResult> Doctors()
        {
            var doctors = await _context.Doctors.Include(d => d.Specialty).Include(d => d.Clinic).ToListAsync();
            return View(doctors);
        }

        // GET: AddDoctor
        public IActionResult AddDoctor()
        {
            ViewData["SpecialtyID"] = new SelectList(_context.Specialties, "SpecialtyID", "SpecialtyName");
            ViewData["ClinicID"] = new SelectList(_context.Clinics, "ClinicID", "Name");
            return View();
        }

        // POST: AddDoctor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDoctor(AddDoctorViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Doctor");
                    var doctor = new Doctor
                    {
                        UserID = user.Id,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        SpecialtyID = model.SpecialtyID,
                        ConsultationFee = model.ConsultationFee,
                        ClinicID = model.ClinicID
                    };
                    _context.Add(doctor);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Doctors));
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            ViewData["SpecialtyID"] = new SelectList(_context.Specialties, "SpecialtyID", "SpecialtyName", model.SpecialtyID);
            ViewData["ClinicID"] = new SelectList(_context.Clinics, "ClinicID", "Name", model.ClinicID);
            return View(model);
        }

        // GET: EditDoctor
        public async Task<IActionResult> EditDoctor(int? id)
        {
            if (id == null) return NotFound();
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return NotFound();
            var user = await _userManager.FindByIdAsync(doctor.UserID);

            var model = new EditDoctorViewModel
            {
                DoctorID = doctor.DoctorID,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                SpecialtyID = doctor.SpecialtyID,
                ClinicID = doctor.ClinicID,
                ConsultationFee = doctor.ConsultationFee,
                Email = user.Email
            };

            ViewData["SpecialtyID"] = new SelectList(_context.Specialties, "SpecialtyID", "SpecialtyName", doctor.SpecialtyID);
            ViewData["ClinicID"] = new SelectList(_context.Clinics, "ClinicID", "Name", doctor.ClinicID);
            return View(model);
        }

        // POST: EditDoctor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDoctor(int id, EditDoctorViewModel model)
        {
            if (id != model.DoctorID) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    var doctorToUpdate = await _context.Doctors.FindAsync(model.DoctorID);
                    if (doctorToUpdate == null) return NotFound();

                    doctorToUpdate.FirstName = model.FirstName;
                    doctorToUpdate.LastName = model.LastName;
                    doctorToUpdate.SpecialtyID = model.SpecialtyID;
                    doctorToUpdate.ClinicID = model.ClinicID;
                    doctorToUpdate.ConsultationFee = model.ConsultationFee;

                    _context.Update(doctorToUpdate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException) { /* Handle exception */ }
                return RedirectToAction(nameof(Doctors));
            }
            ViewData["SpecialtyID"] = new SelectList(_context.Specialties, "SpecialtyID", "SpecialtyName", model.SpecialtyID);
            ViewData["ClinicID"] = new SelectList(_context.Clinics, "ClinicID", "Name", model.ClinicID);
            return View(model);
        }

        // ... (DoctorDetails, DeleteDoctor, etc. actions remain the same) ...
        // GET: Admin/DoctorDetails/5
        public async Task<IActionResult> DoctorDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Find the doctor and include their specialty name
            var doctor = await _context.Doctors
                .Include(d => d.Specialty)
                .FirstOrDefaultAsync(d => d.DoctorID == id);

            if (doctor == null)
            {
                return NotFound();
            }

            // Find the associated user account to get the email
            var user = await _userManager.FindByIdAsync(doctor.UserID);

            // Create the ViewModel
            var model = new DoctorDetailsViewModel
            {
                DoctorID = doctor.DoctorID,
                FullName = $"{doctor.FirstName} {doctor.LastName}",
                Specialty = doctor.Specialty.SpecialtyName,
                ConsultationFee = doctor.ConsultationFee,
                Email = user.Email
            };

            return View(model);
        }

        // GET: Admin/DeleteDoctor/5
        // Shows a confirmation page before deleting a doctor.
        public async Task<IActionResult> DeleteDoctor(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.Specialty)
                .FirstOrDefaultAsync(m => m.DoctorID == id);

            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // POST: Admin/DeleteDoctor/5
        // Performs the actual deletion after confirmation.
        [HttpPost, ActionName("DeleteDoctor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDoctorConfirmed(int id)
        {
            // Find the doctor profile
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return RedirectToAction(nameof(Doctors));
            }

            // Find the associated user login
            var user = await _userManager.FindByIdAsync(doctor.UserID);

            try
            {
                // IMPORTANT: Must delete both the Doctor profile and the User login.
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync(); // First, save changes to the Doctors table.

                if (user != null)
                {
                    await _userManager.DeleteAsync(user); // Then, delete the user account.
                }

                return RedirectToAction(nameof(Doctors));
            }
            catch (DbUpdateException /* ex */)
            {
                // This will catch errors if the doctor cannot be deleted due to existing
                // appointments (because of the 'Restrict' rule in the DbContext).
                // We can add a user-friendly error message to be displayed.
                TempData["Error"] = "This doctor cannot be deleted because they are linked to existing appointments or records.";
                return RedirectToAction(nameof(DeleteDoctor), new { id = id });
            }
        }
    }
}