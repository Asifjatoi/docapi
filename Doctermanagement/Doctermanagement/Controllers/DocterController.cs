using Doctermanagement.Data;
using Doctermanagement.Data.Entities;
using Doctermanagement.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doctermanagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocterController : Controller
    {
        private readonly DoctermanagentDbContext  _Docdb;
        public DocterController(DoctermanagentDbContext _DocContext)
        {
            this._Docdb = _DocContext;
            
        }
        [HttpGet]
        public async Task<IActionResult> GetDocter()
        {
            var docter = await _Docdb.Doctors.ToListAsync();

            return Ok(docter);
        }
        [HttpPost]
        public async Task<IActionResult> CreateDoctor(DocterVM docter)
        {
            if (ModelState.IsValid)
            {
                var doctor = new Docter()
                {
                    DoctorName = docter.DoctorName,
                    Specialty = docter.Specialty
                };

                _Docdb.Doctors.Add(doctor);
                await _Docdb.SaveChangesAsync();

                return Ok(doctor);
            }

            return BadRequest(ModelState);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDoctor(int id, DocterVM Doc)
        {
            try
            {
                if (id <= 0 || id != Doc.Id)
                {
                    return BadRequest("Doctor ID mismatch.");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var doctor = await _Docdb.Doctors.FindAsync(id);

                if (doctor == null)
                {
                    return NotFound("Doctor not found.");
                }

                // Update fields from VM
                doctor.DoctorName = Doc.DoctorName;
                doctor.Specialty = Doc.Specialty;

                await _Docdb.SaveChangesAsync();

                return Ok(Doc);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid Doctor ID.");
                }

                var doctor = await _Docdb.Doctors.FindAsync(id);

                if (doctor == null)
                {
                    return NotFound("Doctor not found.");
                }

                _Docdb.Doctors.Remove(doctor);
                await _Docdb.SaveChangesAsync();

                return Ok("Doctor deleted successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
