using ClinicManagement.Models;
using ClinicManagement.Repository;
using ClinicManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;

namespace ClinicManagement.Controllers
{
    public class SecretaryController : Controller
    {
        private readonly IRepository<Appointment> _appointmentRepo;
        private readonly IRepository<Doctor> _doctorRepo;
        private readonly IRepository<Patient> _patientRepo;
        private readonly IRepository<DoctorSchedule> _scheduleRepo;

        public SecretaryController(
            IRepository<Appointment> appointmentRepo,
            IRepository<Doctor> doctorRepo,
           IRepository<DoctorSchedule> scheduleRepo,
            IRepository<Patient> patientRepo)
        {
            _appointmentRepo = appointmentRepo;
            _doctorRepo = doctorRepo;
            _patientRepo = patientRepo;
            _scheduleRepo = scheduleRepo;
        }

        public IActionResult Index()
        {
            var appointments =  _appointmentRepo.Find(a=>true);

            var list = appointments.Select(a => new
            {
                Id = a.Id,
                DoctorName = _doctorRepo.GetById(a.DoctorId)?.Name,
                PatientName = _patientRepo.GetById(a.PatientId)?.FullName,
                Date = a.AppointmentDate.ToShortDateString(),
                Time = a.StartTime.ToString(@"hh\:mm")
            });

            return View(list);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Doctors =  _doctorRepo.GetAll();
            ViewBag.Patients =  _patientRepo.GetAll();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AppointmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Doctors =  _doctorRepo.GetAll();
                ViewBag.Patients =  _patientRepo.GetAll();
                return View(model);
            }

            var existing =  _appointmentRepo.Find(a =>
                a.DoctorId == model.DoctorId &&
                a.AppointmentDate == model.AppointmentDate &&
                a.StartTime == model.StartTime);

            if (existing.Any())
            {
                ModelState.AddModelError("", "This time slot is already booked!");
                ViewBag.Doctors =  _doctorRepo.GetAll();
                ViewBag.Patients =  _patientRepo.GetAll();
                return View(model);
            }

            model.EndTime = model.StartTime.Add(TimeSpan.FromMinutes(30));

            Appointment ap = new()
            {
                Id = model.Id,
                DoctorId = model.DoctorId,
                PatientId = model.PatientId,
                AppointmentDate = model.AppointmentDate,
                StartTime = model.StartTime,
                EndTime = model.EndTime
            };

            _appointmentRepo.Add(ap);
            _appointmentRepo.Save();

            TempData["success"] = "Appointment created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult GetAvailableSlots(int doctorId, DateTime date)
        {
            var schedule = ( _scheduleRepo.Find(s =>
                s.DoctorId == doctorId &&
                s.DayOfWeek == date.DayOfWeek.ToString())).FirstOrDefault();

            if (schedule == null)
                return Json(new List<string>());

            var bookedTimes = ( _appointmentRepo.Find(a =>
                a.DoctorId == doctorId &&
                a.AppointmentDate == date)).Select(a => a.StartTime).ToList();

            var availableSlots = new List<string>();

            for (var time = schedule.StartTime; time < schedule.EndTime; time = time.Add(TimeSpan.FromMinutes(30)))
            {
                if (!bookedTimes.Contains(time))
                    availableSlots.Add(time.ToString(@"hh\:mm"));
            }

            return Json(availableSlots);
        }
    }
}
