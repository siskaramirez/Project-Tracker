using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Project_Tracker.Data;
using Project_Tracker.Models;
using Project_Tracker.Models.Entities;

namespace Project_Tracker.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public AccountController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Portal()
        {
            return View();
        }

        [HttpGet]
        public IActionResult StudentLogin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> StudentLogin(StudentLoginViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var student = await dbContext.Students.FirstOrDefaultAsync(s => s.StudentNo == viewModel.StudentNo);

            if (student == null)
            {
                ModelState.AddModelError("StudentNo", "The student number is not registered in database.");
                return View(viewModel);
            }

            if (student.Password != viewModel.Password)
            {
                ModelState.AddModelError("Password", "Incorrect password. Please try again.");
                return View(viewModel);
            }

            try
            {
                var inputBirthday = new DateTime(viewModel.BirthYear, viewModel.BirthMonth, viewModel.BirthDay);

                if (student.Birthday.Date == inputBirthday.Date)
                {
                    return RedirectToAction("StudentDashboard", "Account", new { studentId = student.Id });
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The birthdate details do not match in database records.");
                }
            }
            catch (ArgumentOutOfRangeException)
            {
                ModelState.AddModelError(string.Empty, "The selected birthday is invalid.");
            }

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> StudentDashboard(int studentId)
        {
            var student = await dbContext.Students.Include(s => s.Appointments).FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
            {
                return RedirectToAction("StudentLogin");
            }

            ViewBag.PendingCount = student.Appointments.Count(a => a.Status == "Pending");
            ViewBag.ApprovedCount = student.Appointments.Count(a => a.Status == "Approved");
            ViewBag.CompletedCount = student.Appointments.Count(a => a.Status == "Completed");

            var viewModelData = new StudentDashboardViewModel
            {
                StudentProfile = student,
                Appointments = student.Appointments
                .Where(a => (a.Status == "Pending" || a.Status == "Approved") && !a.IsArchived)
                .ToList()
            };

            return View("StudentDashboard", viewModelData);
        }

        [HttpGet]
        public async Task<IActionResult> StudentAppointments(int studentId)
        {
            var student = await dbContext.Students.Include(s => s.Appointments).FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
            {
                return RedirectToAction("StudentLogin");
            }

            var professor = await dbContext.Professors.Include(p => p.Availabilities).Where(p => !p.IsArchived).ToListAsync();

            var appointments = await dbContext.Appointments.Where(a => a.StudentId == studentId && !a.IsArchived).ToListAsync();

            var activeBookings = await dbContext.Appointments
                .Where(a => (a.Status == "Pending" || a.Status == "Approved"))
                .Select(a => new { a.ProfessorId, a.ScheduledDateTime })
                .ToListAsync();

            var occupiedSlots = activeBookings.Select(b => $"{b.ProfessorId}-{b.ScheduledDateTime.DayOfWeek}-{b.ScheduledDateTime.ToString("hh:mm tt").ToLower()}").ToHashSet();

            ViewBag.OccupiedSlots = occupiedSlots;

            var viewModelData = new StudentDashboardViewModel
            {
                StudentProfile = student,
                Professors = professor,
                Appointments = appointments
            };

            return View("StudentAppointments", viewModelData);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAppointment(int AppointmentId, string Topic, string TargetDay, string TargetTimeRange)
        {
            var appointment = await dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == AppointmentId);

            if (appointment == null)
            {
                return RedirectToAction("StudentLogin");
            }

            string dayName = TargetDay.Replace("Day ", "").Trim();
            DayOfWeek TargetDayEnum = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), dayName, true);

            DateTime today = DateTime.Today;
            int daysToMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            DateTime currentWeekMonday = today.AddDays(-daysToMonday);

            int targetDayIndex = (int)TargetDayEnum;
            DateTime exactDate = currentWeekMonday.AddDays(targetDayIndex - 1);

            DateTime parsedTime = DateTime.ParseExact(TargetTimeRange, "hh:mm tt", System.Globalization.CultureInfo.InvariantCulture);
            TimeSpan exactTime = parsedTime.TimeOfDay;

            appointment.Topic = Topic;
            appointment.ScheduledDateTime = exactDate.Date + exactTime;
            appointment.Status = "Pending";

            dbContext.Appointments.Update(appointment);
            await dbContext.SaveChangesAsync();

            return RedirectToAction("StudentAppointments", new { studentId = appointment.StudentId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var appointment = await dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return RedirectToAction("StudentLogin");
            }

            int savedStudentId = appointment.StudentId;

            appointment.Status = "Cancelled";

            dbContext.Appointments.Update(appointment);
            await dbContext.SaveChangesAsync();

            return RedirectToAction("StudentAppointments", new { studentId = savedStudentId });
        }

        [HttpGet]
        public async Task<IActionResult> StudentProfessors(int studentId)
        {
            var student = await dbContext.Students.FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
            {
                return RedirectToAction("StudentLogin");
            }

            var professor = await dbContext.Professors.Include(p => p.Availabilities).Where(p => !p.IsArchived).ToListAsync();

            var activeAppointments = await dbContext.Appointments
                .Where(a => a.Status == "Pending" || a.Status == "Approved")
                .Select(a => new { a.ProfessorId, a.ScheduledDateTime })
                .ToListAsync();

            var takenSlots = activeAppointments.Select(a => $"{a.ProfessorId}-{a.ScheduledDateTime.DayOfWeek}-{a.ScheduledDateTime.ToString("hh:mm tt").ToLower()}").ToList();

            ViewBag.TakenSlots = takenSlots;

            var viewModelData = new StudentDashboardViewModel
            {
                StudentProfile = student,
                Professors = professor
            };

            return View("StudentProfessors", viewModelData);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAppointment(int studentId, string ProfessorName, string Topic, string TargetDay, string TargetTimeRange)
        {
            var student = await dbContext.Students.FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
            {
                return RedirectToAction("StudentLogin");
            }

            var professor = await dbContext.Professors.FirstOrDefaultAsync(p => p.Name == ProfessorName && !p.IsArchived);

            if (professor == null)
            {
                return RedirectToAction("StudentProfessors", new { studentId = studentId });
            }

            string dayName = TargetDay.Replace("Day ", "").Trim();
            DayOfWeek TargetDayEnum = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), dayName, true);

            DateTime today = DateTime.Today;
            int daysToMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            DateTime currentWeekMonday = today.AddDays(-daysToMonday);

            int targetDayIndex = (int)TargetDayEnum;
            DateTime exactDate = currentWeekMonday.AddDays(targetDayIndex - 1);

            DateTime parsedTime = DateTime.ParseExact(TargetTimeRange, "hh:mm tt", System.Globalization.CultureInfo.InvariantCulture);
            TimeSpan exactTime = parsedTime.TimeOfDay;

            var newAppointment = new Appointment
            {
                StudentId = student.Id,
                ProfessorId = professor.Id,
                ProfessorName = ProfessorName,
                Topic = Topic,
                ScheduledDateTime = exactDate.Date + exactTime,
                Status = "Pending",
                IsArchived = false
            };

            dbContext.Appointments.Add(newAppointment);
            await dbContext.SaveChangesAsync();

            return RedirectToAction("StudentProfessors", new { studentId = student.Id });
        }

        [HttpGet]
        public async Task<IActionResult> StudentHistory(int studentId)
        {
            var student = await dbContext.Students.Include(s => s.Appointments).FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
            {
                return RedirectToAction("StudentLogin");
            }

            var viewModelData = new StudentDashboardViewModel
            {
                StudentProfile = student,
                Appointments = student.Appointments
                .Where(a => (a.Status == "Completed" || a.Status == "Declined" || a.Status == "Cancelled") && !a.IsArchived)
                .ToList()
            };

            return View("StudentHistory", viewModelData);
        }

        [HttpGet]
        public IActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AdminLogin(AdminLoginViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var admin = await dbContext.Admins.FirstOrDefaultAsync(a => a.Username == viewModel.Username);

            if (admin == null)
            {
                ModelState.AddModelError("Username", "The username is not registered in database.");
                return View(viewModel);
            }

            if (admin.Password != viewModel.Password)
            {
                ModelState.AddModelError("Password", "Incorrect password. Please try again.");
                return View(viewModel);
            }

            return RedirectToAction("AdminDashboard", "Account", new { adminId = admin.Id });
        }

        [HttpGet]
        public async Task<IActionResult> AdminDashboard(int adminId)
        {
            var admin = await dbContext.Admins.FirstOrDefaultAsync(a => a.Id == adminId);

            if (admin == null)
            {
                return RedirectToAction("AdminLogin");
            }

            var appointment = await dbContext.Appointments
                .Include(a => a.Student)
                .Where(a => (a.Status == "Pending" || a.Status == "Approved") && !a.IsArchived)
                .ToListAsync();

            var viewModelData = new AdminDashboardViewModel
            {
                AdminProfile = admin,
                Appointments = appointment,
                Students = await dbContext.Students.AsNoTracking().ToListAsync(),
                Professors = await dbContext.Professors.AsNoTracking().Where(p => !p.IsArchived).ToListAsync()
            };

            return View("AdminDashboard", viewModelData);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAppointmentStatus(int AppointmentId, string NewStatus, string DetailsOrReason, int adminId)
        {
            var appointment = await dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == AppointmentId);

            if (appointment != null)
            {
                appointment.Status = NewStatus;

                if (NewStatus == "Approved")
                {
                    appointment.MeetingDetails = !string.IsNullOrWhiteSpace(DetailsOrReason) ? DetailsOrReason.Trim() : "Room assignment pending";
                    appointment.DeclineReason = null;
                }
                else if (NewStatus == "Declined")
                {
                    appointment.DeclineReason = !string.IsNullOrWhiteSpace(DetailsOrReason) ? DetailsOrReason.Trim() : "Declined Schedule";
                    appointment.MeetingDetails = null;
                }

                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("AdminDashboard", new { adminId = adminId });
        }

        [HttpGet]
        public async Task<IActionResult> AdminProfessors(int adminId)
        {
            var admin = await dbContext.Admins.FirstOrDefaultAsync(a => a.Id == adminId);

            if (admin == null)
            {
                return RedirectToAction("AdminLogin");
            }

            var professor = await dbContext.Professors
                .Include(p => p.Availabilities)
                .Where(p => !p.IsArchived)
                .ToListAsync();

            var viewModelData = new AdminDashboardViewModel
            {
                AdminProfile = admin,
                Professors = professor
            };

            return View("AdminProfessors", viewModelData);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProfessor(int adminId, string Name, string Email, string OfficeRoom, string Course)
        {
            if (!string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Email))
            {
                var professor = new Professor
                {
                    Name = Name.Trim(),
                    Email = Email.Trim().ToLower(),
                    OfficeRoom = !string.IsNullOrWhiteSpace(OfficeRoom) ? OfficeRoom.Trim() : "N/A",
                    Course = Course.Trim()
                };

                dbContext.Professors.Add(professor);
                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("AdminProfessors", new { adminId = adminId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAvailability(int adminId, int ProfessorId, string Day, string StartHour)
        {
            if (ProfessorId > 0 && !string.IsNullOrEmpty(Day) && !string.IsNullOrEmpty(StartHour))
            {
                string cleanDayStr = Day.Replace("Day ", "").Trim();

                if (Enum.TryParse(cleanDayStr, true, out DayOfWeek parsedDay) && TimeSpan.TryParse(StartHour, out TimeSpan parsedTime))
                {
                    var availability = new ProfessorAvailability
                    {
                        ProfessorId = ProfessorId,
                        Day = parsedDay,
                        StartTime = parsedTime,
                        EndTime = parsedTime.Add(TimeSpan.FromMinutes(30))
                    };

                    dbContext.ProfessorAvailabilities.Add(availability);
                    await dbContext.SaveChangesAsync();
                }
            }

            return RedirectToAction("AdminProfessors", new { adminId = adminId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProfessor(int id, int adminId)
        {
            var professor = await dbContext.Professors.FirstOrDefaultAsync(p => p.Id == id);

            if (professor != null)
            {
                professor.IsArchived = true;
                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("AdminProfessors", new { adminId = adminId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAvailabilitySlot(int id, int adminId)
        {
            var slot = await dbContext.ProfessorAvailabilities.FirstOrDefaultAsync(a => a.Id == id);

            if (slot != null)
            {
                dbContext.ProfessorAvailabilities.Remove(slot);
                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("AdminProfessors", new { adminId = adminId });
        }

        [HttpGet]
        public async Task<IActionResult> AdminHistory(int adminId)
        {
            var admin = await dbContext.Admins.FirstOrDefaultAsync(a => a.Id == adminId);

            if (admin == null)
            {
                return RedirectToAction("AdminLogin");
            }

            var appointment = await dbContext.Appointments
                .Include(a => a.Student)
                .Where(a => (a.Status == "Completed" || a.Status == "Declined") && !a.IsArchived)
                .ToListAsync();

            var viewModelData = new AdminDashboardViewModel
            {
                AdminProfile = admin,
                Appointments = appointment
            };

            return View("AdminHistory", viewModelData);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ArchiveHistory(int id, int userId, string userRole)
        {
            var appointment = await dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id);

            if (appointment != null)
            {
                appointment.IsArchived = true;
                await dbContext.SaveChangesAsync();
            }

            if (userRole == "Admin")
            {
                return RedirectToAction("AdminHistory", new { adminId = userId });
            }

            return RedirectToAction("StudentHistory", new { studentId = userId });
        }
    }
}
