using ClinicManagement.Models;
using ClinicManagement.Repository;
using ClinicManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class PatientController : Controller
    {
        private readonly IRepository<Patient> _patientRepo;

        public PatientController(IRepository<Patient> patientRepo)
        {
            _patientRepo = patientRepo;
        }
        public IActionResult Index()
        {
            var patients =  _patientRepo.GetAll();
            return View(patients);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PatientViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            Patient pat = new()
            {
                Id = model.Id,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                BirthDate = model.BirthDate
            };

            _patientRepo.Add(pat);
            _patientRepo.Save();

            TempData["success"] = "Patient added successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
