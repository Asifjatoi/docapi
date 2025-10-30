using Doctermanagement.Data;
using Doctermanagement.Data.Entities;
using Doctermanagement.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doctermanagement.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : Controller
    {
        private readonly DoctermanagentDbContext _pdb;
        public PatientController(DoctermanagentDbContext pcontext)
        {
            this._pdb = pcontext;
            
        }
        [HttpGet]
         public async Task<IActionResult> GetPatients()
         {
             var patient = await _pdb.Patients.ToListAsync();

             return Ok(patient);
         }
        [HttpPost]
        public async Task<IActionResult> CreatePatient([FromBody] PatientVM obj)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var patient = new Patient
            {
                FirstName = obj.FirstName,
                LastName = obj.LastName,
                Email = obj.Email,
                RoomID = obj.RoomID
            };

            _pdb.Patients.Add(patient);
            await _pdb.SaveChangesAsync();

            return Ok(patient);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, PatientVM obj)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Patient ID.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var patient = await _pdb.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound("Patient not found.");
            }

            // Update fields
            patient.FirstName = obj.FirstName;
            patient.LastName = obj.LastName;
            patient.Email = obj.Email;
            patient.RoomID = obj.RoomID;

            await _pdb.SaveChangesAsync();

            return Ok(obj);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid Patient ID.");
                }

                var patient = await _pdb.Patients.FindAsync(id);
                if (patient == null)
                {
                    return NotFound("Patient not found.");
                }

                _pdb.Patients.Remove(patient);
                await _pdb.SaveChangesAsync();

                return Ok("Patient deleted successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
