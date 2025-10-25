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
    [Authorize(Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DoctorController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Doctor/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserID == userId);
            if (doctor == null) return NotFound("Doctor profile not found.");

            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Payments) // <-- MAKE SURE THIS LINE IS HERE
                .Where(a => a.DoctorID == doctor.DoctorID)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync();

            return View(appointments);
        }

        // This action is called by the buttons on the dashboard
        // GET: /Doctor/UpdateAppointmentStatus/5?status=Confirmed
        public async Task<IActionResult> UpdateAppointmentStatus(int id, string status)
        {
            // 1. Find the appointment in the database
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            // Optional: Add security check to ensure this appointment belongs to the logged-in doctor
            // (We will add this in a later, more advanced step)

            // 2. Update the status
            appointment.Status = status;

            // 3. Save the changes
            _context.Update(appointment);
            await _context.SaveChangesAsync();

            // 4. Redirect back to the dashboard
            return RedirectToAction(nameof(Dashboard));
        }

        // GET: /Doctor/ViewConsultation/5
        // This action shows the consultation details and the form for notes.
        public async Task<IActionResult> ViewConsultation(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.AppointmentID == id);

            if (appointment == null)
            {
                return NotFound();
            }

            // Check if a medical record already exists for this appointment
            var medicalRecord = await _context.MedicalRecords
                .FirstOrDefaultAsync(mr => mr.AppointmentID == id);

            var model = new ConsultationViewModel
            {
                AppointmentID = appointment.AppointmentID,
                PatientName = $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
                AppointmentDateTime = appointment.AppointmentDateTime,
                // Populate form fields if a record already exists
                RecordID = medicalRecord?.RecordID,
                Diagnosis = medicalRecord?.Diagnosis,
                Prescription = medicalRecord?.Prescription
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ViewConsultation(ConsultationViewModel model)
        {
            // 🎯 FIX: Remove the display-only fields from validation.
            ModelState.Remove("PatientName");
            ModelState.Remove("AppointmentDateTime");

            if (!ModelState.IsValid)
            {
                // If validation still fails, it's a real error on a different field.
                return View(model);
            }

            var appointment = await _context.Appointments.FindAsync(model.AppointmentID);
            if (appointment == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserID == userId);

            if (model.RecordID == null) // Create new record
            {
                var newRecord = new MedicalRecord
                {
                    AppointmentID = model.AppointmentID,
                    PatientID = appointment.PatientID,
                    DoctorID = doctor.DoctorID,
                    Diagnosis = model.Diagnosis,
                    Prescription = model.Prescription,
                    DateCreated = DateTime.UtcNow
                };
                _context.MedicalRecords.Add(newRecord);
            }
            else // Update existing record
            {
                var existingRecord = await _context.MedicalRecords.FindAsync(model.RecordID);
                existingRecord.Diagnosis = model.Diagnosis;
                existingRecord.Prescription = model.Prescription;
                _context.MedicalRecords.Update(existingRecord);
            }

            // Mark the appointment as completed
            appointment.Status = "Completed";
            _context.Appointments.Update(appointment);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Dashboard));
        }

        // GET: /Doctor/ViewPastAppointmentDetails/5
        public async Task<IActionResult> ViewPastAppointmentDetails(int id)
        {
            // ... (existing code to get the doctor)

            // Modify the query to include payment data
            var medicalRecord = await _context.MedicalRecords
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a.Patient)
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a.Payments) // --- ADD THIS LINE ---
                .FirstOrDefaultAsync(mr => mr.AppointmentID == id);

            // ... (existing security checks)

            var model = new PastAppointmentDetailsViewModel
            {
                // ... (existing properties)
                Prescription = medicalRecord.Prescription,
                // --- ADD THIS LINE ---
                PaymentStatus = medicalRecord.Appointment.Payments.Any(p => p.Status == "Paid") ? "Paid" : "Pending"
            };

            return View(model);
        }

        // GET: /Doctor/MyProfile
        public async Task<IActionResult> MyProfile()
        {
            var userId = _userManager.GetUserId(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserID == userId);
            if (doctor == null) return NotFound();

            var user = await _userManager.FindByIdAsync(userId);

            var model = new DoctorProfileViewModel
            {
                //... existing properties
                DoctorID = doctor.DoctorID,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                SpecialtyID = doctor.SpecialtyID,
                ConsultationFee = doctor.ConsultationFee,
                Email = user.Email,
                Biography = doctor.Biography // --- ADD THIS ---
            };

            ViewData["SpecialtyID"] = new SelectList(_context.Specialties, "SpecialtyID", "SpecialtyName", doctor.SpecialtyID);
            return View(model);
        }

        // POST: /Doctor/MyProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MyProfile(DoctorProfileViewModel model)
        {
            ModelState.Remove("Email");

            if (ModelState.IsValid)
            {
                var doctorToUpdate = await _context.Doctors.FindAsync(model.DoctorID);
                //... null check and security check

                doctorToUpdate.FirstName = model.FirstName;
                doctorToUpdate.LastName = model.LastName;
                doctorToUpdate.SpecialtyID = model.SpecialtyID;
                doctorToUpdate.ConsultationFee = model.ConsultationFee;
                doctorToUpdate.Biography = model.Biography; // --- ADD THIS ---

                _context.Update(doctorToUpdate);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Your profile has been updated successfully!";
                return RedirectToAction(nameof(MyProfile));
            }

            ViewData["SpecialtyID"] = new SelectList(_context.Specialties, "SpecialtyID", "SpecialtyName", model.SpecialtyID);
            return View(model);
        }

        // GET: /Doctor/Reschedule/5
        public async Task<IActionResult> Reschedule(int id)
        {
            var appointment = await _context.Appointments.Include(a => a.Patient).FirstOrDefaultAsync(a => a.AppointmentID == id);
            if (appointment == null) return NotFound();

            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.DoctorID == appointment.DoctorID);

            // --- Availability Calculation Logic ---
            var availableTimeSlots = new List<SelectListItem>();
            var doctorSchedules = await _context.Schedules.Where(s => s.DoctorID == doctor.DoctorID).ToListAsync();
            // Exclude the current appointment from the 'booked' list, so its own slot shows as available if needed.
            var bookedAppointments = await _context.Appointments
                .Where(a => a.DoctorID == doctor.DoctorID && a.AppointmentID != id && a.AppointmentDateTime > DateTime.Now)
                .ToListAsync();

            for (int i = 0; i < 14; i++)
            {
                var date = DateTime.Today.AddDays(i);
                var dayOfWeek = (int)date.DayOfWeek + 1;
                var scheduleForDay = doctorSchedules.FirstOrDefault(s => s.DayOfWeek == dayOfWeek);
                if (scheduleForDay != null)
                {
                    for (var time = scheduleForDay.StartTime; time < scheduleForDay.EndTime; time = time.Add(new TimeSpan(1, 0, 0)))
                    {
                        var slotDateTime = date.Add(time);
                        if (slotDateTime > DateTime.Now && !bookedAppointments.Any(a => a.AppointmentDateTime == slotDateTime))
                        {
                            availableTimeSlots.Add(new SelectListItem
                            {
                                Value = slotDateTime.ToString("o"),
                                Text = slotDateTime.ToString("dddd, MMMM dd 'at' hh:mm tt")
                            });
                        }
                    }
                }
            }

            var model = new RescheduleViewModel
            {
                AppointmentID = appointment.AppointmentID,
                PatientName = $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
                CurrentAppointmentTime = appointment.AppointmentDateTime,
                AvailableSlots = availableTimeSlots
            };

            return View(model);
        }

        // POST: /Doctor/Reschedule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reschedule(RescheduleViewModel model)
        {
            ModelState.Remove("PatientName");
            ModelState.Remove("CurrentAppointmentTime");
            ModelState.Remove("AvailableSlots");

            if (ModelState.IsValid)
            {
                var appointmentToUpdate = await _context.Appointments.FindAsync(model.AppointmentID);
                if (appointmentToUpdate == null) return NotFound();

                appointmentToUpdate.AppointmentDateTime = DateTime.Parse(model.SelectedSlot, null, System.Globalization.DateTimeStyles.RoundtripKind);
                _context.Update(appointmentToUpdate);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Dashboard));
            }

            // If validation fails, redirect back to the GET action to repopulate the form
            return RedirectToAction("Reschedule", new { id = model.AppointmentID });
        }
    }
}