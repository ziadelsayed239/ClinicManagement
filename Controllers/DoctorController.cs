using ClinicManagement.Models;
using ClinicManagement.Repository;
using ClinicManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IRepository<Doctor> _doctorRepo;
        private readonly IRepository<DoctorSchedule> _scheduleRepo;
        private readonly IRepository<Specialty> _specialtyRepo;

        public DoctorController(IRepository<Doctor> doctorRepo, IRepository<DoctorSchedule> scheduleRepo, IRepository<Specialty> specialtyRepo)
        {
            _doctorRepo = doctorRepo;
            _scheduleRepo = scheduleRepo;
            _specialtyRepo = specialtyRepo;
        }

        public IActionResult Index()
        {
            var doctors = _doctorRepo.GetAllIncluding(d => d.Specialty);
            return View(doctors);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new DoctorViewModel
            {
                Specialties = _specialtyRepo.GetAll()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DoctorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Specialties = _specialtyRepo.GetAll();
                return View(model);
            }

            Doctor doc = new()
            {
                Name = model.Name,
                SpecId = model.SpecId
            };

            _doctorRepo.Add(doc);
            _doctorRepo.Save();

            TempData["success"] = "Doctor added successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            Doctor oldDoc = _doctorRepo.GetById(id);

            if (oldDoc == null)
            {
                TempData["error"] = "Doctor not found!";
                return RedirectToAction(nameof(Index));
            }

            DoctorViewModel model = new()
            {
                Id = oldDoc.Id,
                Name = oldDoc.Name,
                SpecId = oldDoc.SpecId,
                Specialties = _specialtyRepo.GetAll()
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(DoctorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Specialties = _specialtyRepo.GetAll(); // لازم ترجّعها عشان لو حصل Error
                return View(model);
            }

            Doctor doc = _doctorRepo.GetById(model.Id);

            if (doc == null)
            {
                TempData["error"] = "Doctor not found!";
                return RedirectToAction(nameof(Index));
            }

            doc.Name = model.Name;
            doc.SpecId = model.SpecId;

            _doctorRepo.Update(doc);
            _doctorRepo.Save();

            TempData["success"] = "Doctor updated successfully!";
            return RedirectToAction(nameof(Index));
        }




        [HttpGet]
        public IActionResult AddSchedule(int doctorId)
        {
            var doctor = _doctorRepo.GetById(doctorId);
            var viewModel = new DoctorScheduleViewModel
            {
                DoctorId = doctor.Id,
                DoctorName = doctor.Name,
                SpecialtyName = doctor.Specialty?.Name 
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSchedule(DoctorScheduleViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var schedule = new DoctorSchedule
            {
                DoctorId = model.DoctorId,
                DayOfWeek = model.DayOfWeek,
                StartTime = model.StartTime,
                EndTime = model.EndTime
            };

            _scheduleRepo.Add(schedule);
            _scheduleRepo.Save();

            TempData["success"] = "Schedule added successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Schedules(int id)
        {
            var doctor = _doctorRepo.GetAllIncluding(d => d.Specialty, d => d.Schedules)
                .FirstOrDefault(d => d.Id == id);
            var viewModel = doctor.Schedules.Select(s => new DoctorScheduleViewModel
            {
                Id=s.Id,
                DoctorId = doctor.Id,
                DoctorName = doctor.Name,
                SpecialtyName = doctor.Specialty?.Name,
                DayOfWeek = s.DayOfWeek,
                StartTime = s.StartTime,
                EndTime = s.EndTime
            }).ToList();

            ViewBag.DoctorName = doctor.Name;
            ViewBag.Specialty = doctor.Specialty?.Name;

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult EditSchedule(int id)
        {
            var schedule = _scheduleRepo.GetAllIncluding(
                s => s.Doctor,
                s => s.Doctor.Specialty
            ).FirstOrDefault(s => s.Id == id);

            var viewModel = new DoctorScheduleViewModel
            {
                Id = schedule.Id,
                DoctorId = schedule.DoctorId,
                DoctorName = schedule.Doctor?.Name,
                SpecialtyName = schedule.Doctor?.Specialty?.Name,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime
            };

            return View(viewModel);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSchedule(DoctorScheduleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var schedule = _scheduleRepo.GetById(model.Id);

            schedule.DayOfWeek = model.DayOfWeek;
            schedule.StartTime = model.StartTime;
            schedule.EndTime = model.EndTime;

            _scheduleRepo.Update(schedule);
            _scheduleRepo.Save();

            TempData["success"] = "Schedule updated successfully!";
            return RedirectToAction("Schedules", new { id = schedule.DoctorId });
        }
        [HttpGet]
        public IActionResult DeleteSchedule(int id)
        {
            var schedule = _scheduleRepo.GetById(id);
            if (schedule == null)
            {
                TempData["error"] = "Schedule not found!";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new DoctorScheduleViewModel
            {
                DoctorId = schedule.DoctorId,
                DoctorName = schedule.Doctor?.Name,
                SpecialtyName = schedule.Doctor?.Specialty?.Name,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("DeleteSchedule")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteScheduleConfirmed(int id)
        {
            var schedule = _scheduleRepo.GetById(id);
            if (schedule == null)
            {
                TempData["error"] = "Schedule not found!";
                return RedirectToAction(nameof(Index));
            }

            int doctorId = schedule.DoctorId;
            _scheduleRepo.Delete(schedule);
            _scheduleRepo.Save();

            TempData["success"] = "Schedule deleted successfully!";
            return RedirectToAction("Schedules", new { id = doctorId });
        }

    }
}
