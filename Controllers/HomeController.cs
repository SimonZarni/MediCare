using MediCare.Data; // <-- ADD THIS
using MediCare.Models;
using MediCare.ViewModels; // <-- ADD THIS
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore; // <-- ADD THIS
using System.Diagnostics;

namespace MediCare.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context; // <-- ADD THIS
        private ApplicationDbContext? context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context; // Correct assignment
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> FindDoctor(string searchString, string specialtyFilter, int? locationFilter)
        {
            var doctorsQuery = _context.Doctors.Include(d => d.Specialty).Include(d => d.Clinic).AsQueryable();

            if (!string.IsNullOrEmpty(specialtyFilter))
            {
                doctorsQuery = doctorsQuery.Where(d => d.Specialty.SpecialtyName == specialtyFilter);
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                doctorsQuery = doctorsQuery.Where(d => d.FirstName.Contains(searchString) || d.LastName.Contains(searchString));
            }
            if (locationFilter.HasValue)
            {
                doctorsQuery = doctorsQuery.Where(d => d.ClinicID == locationFilter.Value);
            }

            var doctors = await doctorsQuery
                .Select(d => new FindDoctorViewModel
                {
                    DoctorID = d.DoctorID,
                    FullName = "Dr. " + d.FirstName + " " + d.LastName,
                    Specialty = d.Specialty.SpecialtyName,
                    ConsultationFee = d.ConsultationFee
                })
                .ToListAsync();

            ViewData["Specialties"] = new SelectList(await _context.Specialties.Select(s => s.SpecialtyName).Distinct().ToListAsync());
            ViewData["Locations"] = new SelectList(await _context.Clinics.OrderBy(c => c.Name).ToListAsync(), "ClinicID", "Name");
            ViewData["CurrentFilter"] = searchString;

            return View(doctors);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
