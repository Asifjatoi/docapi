using Doctermanagement.Data;
using Doctermanagement.Data.Entities;
using Doctermanagement.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doctermanagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppoinmentController : Controller
    {
        private readonly DoctermanagentDbContext _db;
        public AppoinmentController( DoctermanagentDbContext _context)
        {
            this._db = _context;
            
        }
        [HttpGet]
        public async Task<IActionResult> GetAppoinment()
        {
            var Appoinment = await _db.Appointments.ToListAsync();

            return Ok(Appoinment);
        }
        [HttpPost]
        public async Task<IActionResult> Create(AppointmentVM obj)
        {
            if (ModelState.IsValid)
            {
                var appointment = new Appointment()
                {
                    PatientID = obj.PatientID,
                    DoctorID = obj.DoctorID,
                    AppointmentDate = obj.AppointmentDate,
                    AppointmentTime = obj.AppointmentTime
                };

                _db.Appointments.Add(appointment);
                await _db.SaveChangesAsync();
            }
            return Ok(obj);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppointment(int id, Appointment updatedAppointment)
        {
            try
            {
                if (id != updatedAppointment.AppointmentID)
                {
                    return BadRequest("Appointment ID mismatch.");
                }

                var appointment = await _db.Appointments.FindAsync(id);

                if (appointment == null)
                {
                    return NotFound("Appointment not found.");
                }

                // Update fields
                appointment.PatientID = updatedAppointment.PatientID;
                appointment.DoctorID = updatedAppointment.DoctorID;
                appointment.AppointmentDate = updatedAppointment.AppointmentDate;
                appointment.AppointmentTime = updatedAppointment.AppointmentTime;

                // Save changes
                await _db.SaveChangesAsync();

                return Ok(updatedAppointment);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            try
            {
                var appointment = await _db.Appointments.FindAsync(id);

                if (appointment == null)
                {
                    return NotFound("Appointment not found.");
                }

                _db.Appointments.Remove(appointment);
                await _db.SaveChangesAsync();

                return Ok("Appointment deleted successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
