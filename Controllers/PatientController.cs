using MediCare.Data;
using MediCare.Models;
using MediCare.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MediCare.Controllers
{
    [Authorize(Roles = "Patient")]
    public class PatientController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public PatientController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Patient/BookAppointment/5
        // Shows the booking form with calculated available slots.
        public async Task<IActionResult> BookAppointment(int id)
        {
            var doctor = await _context.Doctors.Include(d => d.Specialty).FirstOrDefaultAsync(d => d.DoctorID == id);
            if (doctor == null) return NotFound();

            // --- Availability Calculation Logic ---
            var availableTimeSlots = new List<SelectListItem>();
            var doctorSchedules = await _context.Schedules.Where(s => s.DoctorID == id).ToListAsync();
            var bookedAppointments = await _context.Appointments
                .Where(a => a.DoctorID == id && a.AppointmentDateTime > DateTime.Now)
                .ToListAsync();

            // Generate slots for the next 14 days
            for (int i = 0; i < 14; i++)
            {
                var date = DateTime.Today.AddDays(i);
                var dayOfWeek = (int)date.DayOfWeek + 1; // Our DayOfWeek is 1-7 (Sun-Sat)

                var scheduleForDay = doctorSchedules.FirstOrDefault(s => s.DayOfWeek == dayOfWeek);
                if (scheduleForDay != null)
                {
                    // Loop from start to end time, creating 1-hour slots
                    for (var time = scheduleForDay.StartTime; time < scheduleForDay.EndTime; time = time.Add(new TimeSpan(1, 0, 0)))
                    {
                        var slotDateTime = date.Add(time);

                        if (slotDateTime > DateTime.Now) // Only add future slots
                        {
                            // Check if the slot is already booked
                            if (!bookedAppointments.Any(a => a.AppointmentDateTime == slotDateTime))
                            {
                                availableTimeSlots.Add(new SelectListItem
                                {
                                    Value = slotDateTime.ToString("o"), // ISO 8601 format
                                    Text = slotDateTime.ToString("dddd, MMMM dd 'at' hh:mm tt")
                                });
                            }
                        }
                    }
                }
            }

            var model = new BookAppointmentViewModel
            {
                DoctorID = doctor.DoctorID,
                DoctorName = "Dr. " + doctor.FirstName + " " + doctor.LastName,
                Specialty = doctor.Specialty.SpecialtyName,
                ConsultationFee = doctor.ConsultationFee,
                AvailableSlots = availableTimeSlots
            };

            return View(model);
        }

        // POST: /Patient/BookAppointment
        // Processes the booking submission.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAppointment(BookAppointmentViewModel model)
        {
            // Remove display-only or non-submitted properties from validation before checking.
            ModelState.Remove("DoctorName");
            ModelState.Remove("Specialty");
            ModelState.Remove("AvailableSlots");

            if (ModelState.IsValid)
            {
                // Get the currently logged-in patient.
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserID == userId);
                if (patient == null)
                {
                    return Unauthorized();
                }

                // Create a new Appointment object from the form data.
                var appointment = new Appointment
                {
                    DoctorID = model.DoctorID,
                    PatientID = patient.PatientID,
                    // Parse the selected string from the dropdown back into a DateTime.
                    AppointmentDateTime = DateTime.Parse(model.SelectedSlot, null, System.Globalization.DateTimeStyles.RoundtripKind),
                    PatientNotes = model.PatientNotes,
                    Status = "Scheduled" // Initial status before payment is confirmed.
                };

                // Add the appointment to the database.
                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                // Redirect to the payment page, passing the new AppointmentID.
                return RedirectToAction("MakePayment", new { id = appointment.AppointmentID });
            }

            // If validation fails, redirect back to the booking form so the user can try again.
            return RedirectToAction("BookAppointment", new { id = model.DoctorID });
        }

        // GET: /Patient/MyAppointments
        public async Task<IActionResult> MyAppointments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserID == userId);
            if (patient == null) return Unauthorized("Patient profile not found.");

            var appointments = await _context.Appointments
                .Where(a => a.PatientID == patient.PatientID)
                .Include(a => a.Doctor.Specialty)
                .Include(a => a.Payments)
                .OrderByDescending(a => a.AppointmentDateTime)
                .Select(a => new PatientAppointmentViewModel
                {
                    AppointmentID = a.AppointmentID,
                    DoctorFullName = "Dr. " + a.Doctor.FirstName + " " + a.Doctor.LastName,
                    Specialty = a.Doctor.Specialty.SpecialtyName,
                    AppointmentDateTime = a.AppointmentDateTime,
                    Status = a.Status,
                    PaymentStatus = a.Payments.Any(p => p.Status == "Paid") ? "Paid" : "Pending",
                    // --- THIS LOGIC IS NOW CORRECT ---
                    HasFeedback = _context.Feedback.Any(f => f.AppointmentID == a.AppointmentID)
                })
                .ToListAsync();

            return View(appointments);
        }

        // GET: /Patient/ViewMedicalRecord/5
        public async Task<IActionResult> ViewMedicalRecord(int id) // id is the AppointmentID
        {
            // 1. Update the query to include payment information
            var medicalRecord = await _context.MedicalRecords
                .Include(mr => mr.Doctor)
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a.Payments) // <-- Add this to get payment data
                .FirstOrDefaultAsync(mr => mr.AppointmentID == id);

            if (medicalRecord == null)
            {
                return RedirectToAction(nameof(MyAppointments));
            }

            // 2. Security Check (existing code)
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserID == currentUserId);
            if (medicalRecord.PatientID != patient.PatientID)
            {
                return Unauthorized();
            }

            // 3. Create the ViewModel and populate the new property
            var model = new MedicalRecordViewModel
            {
                DoctorName = $"Dr. {medicalRecord.Doctor.FirstName} {medicalRecord.Doctor.LastName}",
                AppointmentDate = medicalRecord.Appointment.AppointmentDateTime,
                Diagnosis = medicalRecord.Diagnosis,
                Prescription = medicalRecord.Prescription,
                // --- ADD THIS LOGIC ---
                PaymentStatus = medicalRecord.Appointment.Payments.Any(p => p.Status == "Paid") ? "Paid" : "Pending"
            };

            return View(model);
        }

        // GET: /Patient/BookingConfirmation/5
        public async Task<IActionResult> BookingConfirmation(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                .ThenInclude(d => d.Specialty)
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.AppointmentID == id);

            if (appointment == null) return NotFound();

            return View(appointment);
        }

        // GET: /Patient/MakePayment/5
        // This action shows the payment page.
        public async Task<IActionResult> MakePayment(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.AppointmentID == id);

            if (appointment == null) return NotFound();

            // Security Check: Ensure the appointment belongs to the logged-in patient.
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserID == userId);
            if (appointment.PatientID != patient.PatientID) return Unauthorized();

            var model = new PaymentViewModel
            {
                AppointmentID = appointment.AppointmentID,
                DoctorName = $"Dr. {appointment.Doctor.FirstName} {appointment.Doctor.LastName}",
                AppointmentDateTime = appointment.AppointmentDateTime,
                ConsultationFee = appointment.Doctor.ConsultationFee
            };

            return View(model);
        }

        // POST: /Patient/MakePayment
        // This action processes the simulated payment.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MakePayment(PaymentViewModel model)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.AppointmentID == model.AppointmentID);

            if (appointment == null) return NotFound();

            // 1. Create a Payment record
            var payment = new Payment
            {
                AppointmentID = appointment.AppointmentID,
                Amount = appointment.Doctor.ConsultationFee,
                PaymentDate = DateTime.UtcNow,
                Status = "Paid",
                PaymentMethod = "Simulated Card" // In a real app, this would be dynamic
            };
            _context.Payments.Add(payment);

            // 2. Update the Appointment status from "Scheduled" to "Confirmed"
            appointment.Status = "Confirmed";
            _context.Appointments.Update(appointment);

            // 3. Save all changes to the database
            await _context.SaveChangesAsync();

            // 4. Redirect to the final confirmation page
            return RedirectToAction("BookingConfirmation", new { id = appointment.AppointmentID });
        }

        // GET: /Patient/LeaveFeedback/5
        public async Task<IActionResult> LeaveFeedback(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.AppointmentID == id);

            if (appointment == null) return NotFound();

            var model = new LeaveFeedbackViewModel
            {
                AppointmentID = appointment.AppointmentID,
                DoctorName = $"Dr. {appointment.Doctor.FirstName} {appointment.Doctor.LastName}"
            };

            return View(model);
        }

        // POST: /Patient/LeaveFeedback
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LeaveFeedback(LeaveFeedbackViewModel model)
        {
            ModelState.Remove("DoctorName");

            if (ModelState.IsValid)
            {
                var appointment = await _context.Appointments.FindAsync(model.AppointmentID);
                var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserID == _userManager.GetUserId(User));
                if (appointment == null || patient == null) return NotFound();

                var feedback = new Feedback
                {
                    AppointmentID = model.AppointmentID, // This is now correct
                    PatientID = patient.PatientID,
                    DoctorID = appointment.DoctorID,
                    Rating = model.Rating,
                    Comments = model.Comments,
                    FeedbackDate = DateTime.UtcNow
                };

                _context.Feedback.Add(feedback);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(MyAppointments));
            }
            return View(model);
        }

        // GET: /Patient/MyProfile
        public async Task<IActionResult> MyProfile()
        {
            var userId = _userManager.GetUserId(User);
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserID == userId);
            if (patient == null) return NotFound();

            var user = await _userManager.FindByIdAsync(userId);

            var model = new PatientProfileViewModel
            {
                PatientID = patient.PatientID,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Email = user.Email,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                PhoneNumber = patient.PhoneNumber
            };

            return View(model);
        }

        // POST: /Patient/MyProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MyProfile(PatientProfileViewModel model)
        {
            // Remove read-only fields from validation
            ModelState.Remove("FirstName");
            ModelState.Remove("LastName");
            ModelState.Remove("Email");

            if (ModelState.IsValid)
            {
                var patientToUpdate = await _context.Patients.FindAsync(model.PatientID);
                if (patientToUpdate == null) return NotFound();

                // Security check
                var currentUserId = _userManager.GetUserId(User);
                if (patientToUpdate.UserID != currentUserId) return Forbid();

                patientToUpdate.DateOfBirth = model.DateOfBirth;
                patientToUpdate.Gender = model.Gender;
                patientToUpdate.PhoneNumber = model.PhoneNumber;

                _context.Update(patientToUpdate);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Your profile has been updated successfully!";
                return RedirectToAction(nameof(MyProfile));
            }

            return View(model);
        }
    }
}