using DoctorManagementSystem.DataAccess;
using DoctorManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class DoctorController : Controller
{

    private ApplicationDbContext _dbContext = new ApplicationDbContext();
    //public IActionResult Index()
    //{
    //    var doctors = _dbContext.Doctors.Include(d => d.Specialization).AsQueryable();
    //    //var Doctors = _dBContext.Doctors.ToList();

    //    return View(doctors);

    //}




public IActionResult Index(string searchName, string searchSpecialization)
{
    var doctors = _dbContext.Doctors.AsQueryable();

    // فلترة بالاسم
    if (!string.IsNullOrEmpty(searchName))
    {
        doctors = doctors.Where(d => d.Name.Contains(searchName));
    }

        if (!string.IsNullOrEmpty(searchSpecialization))
        {
            doctors = doctors.Where(d => d.Specialization.Name.Contains(searchSpecialization));
        }

        return View(doctors.ToList());
}


public IActionResult CompleteAppointment(int id)
{
    var doctor = _dbContext.Doctors
        .Where(d => d.Id == id)
        .FirstOrDefault();

    if (doctor == null)
    {
        return NotFound();
    }

    return View(doctor);
}

    //public IActionResult BookAppointment(int id)
    //{
    //    var doctor = _dbContext.Doctors
    //        .Where(d => d.Id == id)
    //        .FirstOrDefault();
    //    if (doctor == null)
    //    {
    //        return NotFound();
    //    }
    //    return View(doctor);
    //}

    public IActionResult BookAppointment(string searchName, string searchSpecialization)
    {
        var doctors = _dbContext.Doctors
            .Include(d => d.Specialization)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchName))
            doctors = doctors.Where(d => d.Name.Contains(searchName));

        if (!string.IsNullOrEmpty(searchSpecialization))
            doctors = doctors.Where(d => d.Specialization.Name.Contains(searchSpecialization));

        return View(doctors.ToList());
    }

    // GET: Doctor/Enroll/1
    public IActionResult Enroll(int id)
{
    var doctor = _dbContext.Doctors.FirstOrDefault(d => d.Id == id);
    if (doctor == null) return NotFound();

    var availableSlots = new List<DateTime>();
    var startDate = DateTime.Today;

    // generate for 1 week
    for (int day = 0; day < 7; day++)
    {
        var currentDay = startDate.AddDays(day);

        if (currentDay.DayOfWeek == DayOfWeek.Friday || currentDay.DayOfWeek == DayOfWeek.Saturday)
            continue;

        var startTime = new DateTime(currentDay.Year, currentDay.Month, currentDay.Day, 8, 0, 0);
        var endTime = new DateTime(currentDay.Year, currentDay.Month, currentDay.Day, 17, 0, 0);

        for (var time = startTime; time < endTime; time = time.AddMinutes(30))
        {
            availableSlots.Add(time);
        }
    }

    ViewBag.Doctor = doctor;
    ViewBag.AvailableSlots = availableSlots;

    return View(new Appointment { DoctorId = doctor.Id });
}

// POST: Doctor/Enroll
[HttpPost]
public IActionResult Enroll(Appointment appointment)
{
    if (ModelState.IsValid)
    {
        _dbContext.Appointments.Add(appointment);
        _dbContext.SaveChanges();
        return RedirectToAction("Index"); // بعد الحجز يرجع لليستة
    }

    // ❌ لو الـ POST fail، لازم نرجع الـ ViewBag تاني
    var doctor = _dbContext.Doctors.FirstOrDefault(d => d.Id == appointment.DoctorId);
    ViewBag.Doctor = doctor;
    ViewBag.AvailableSlots = new List<DateTime>(); // ممكن تعمل نفس الكود بتاع الـ GET
    return View(appointment);
}





}


