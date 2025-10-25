using ClinicManagement.Models;
using ClinicManagement.Repository;
using ClinicManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ClinicManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IRepository<Specialty> _specialtyRepo;
        public HomeController(ILogger<HomeController> logger, IRepository<Specialty> _specialtyRepo)
        {
            _logger = logger;
            this._specialtyRepo = _specialtyRepo;
        }

        public IActionResult Index()
        {
            var spes = _specialtyRepo.GetAll().ToList();
            return View(spes);
        }

        public IActionResult AddSpecialty()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddSpecialty(SpecialtyViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            Specialty newSpec = new()
            {
                Name = model.Name
            };
            _specialtyRepo.Add(newSpec);
            _specialtyRepo.Save();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            Specialty oldSpec= _specialtyRepo.GetById(id);
            SpecialtyViewModel model = new()
            {
                Name = oldSpec.Name
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(SpecialtyViewModel model)
        {
            if (ModelState.IsValid)
            {
                Specialty newSpec = _specialtyRepo.GetById(model.Id);
                newSpec.Name = model.Name;
                _specialtyRepo.Update(newSpec);
                _specialtyRepo.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public IActionResult Delete(int id)
        {
            Specialty deletedSpec=_specialtyRepo.GetById(id);
            _specialtyRepo.Delete(deletedSpec);
            _specialtyRepo.Save();
            return RedirectToAction(nameof(Index));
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
