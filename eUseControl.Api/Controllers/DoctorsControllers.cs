using eUseControl.Domain.Models;
using eUseControl.Domain.Models.Doctor;
using Microsoft.AspNetCore.Mvc;

namespace eUseControl.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DoctorsController : ControllerBase
{
   
    private static List<DoctorDto> _doctors = new()
    {
        new DoctorDto { Id = 1, Name = "Ion Popescu",   Specialty = "Cardiologie" },
        new DoctorDto { Id = 2, Name = "Maria Ionescu", Specialty = "Dermatologie" },
    };

 
    private static int _nextId = 3;

    
    [HttpGet]
    
    public ActionResult<List<DoctorDto>> GetAll()
    {
        
        return Ok(_doctors);
    }

    
    [HttpGet("{id:int}")]
    public ActionResult<DoctorDto> GetById(int id)
    {
        
        var doctor = _doctors.FirstOrDefault(d => d.Id == id);

       
        if (doctor is null)
           
            return NotFound();

        return Ok(doctor);
    }

    
    [HttpPost]
    
    public ActionResult<DoctorDto> Create([FromBody] DoctorDto dto)
    {
       
        dto.Id = _nextId++;

       
        _doctors.Add(dto);

       
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

     
    [HttpPut("{id:int}")]
    public ActionResult<DoctorDto> Update(int id, [FromBody] DoctorDto dto)
    {
        
        var index = _doctors.FindIndex(d => d.Id == id);

     
        if (index == -1)
            return NotFound();

        dto.Id = id;

        _doctors[index] = dto;

        return Ok(dto);
    }

    
    [HttpDelete("{id:int}")]
   
    public IActionResult Delete(int id)
    {
        var doctor = _doctors.FirstOrDefault(d => d.Id == id);

        if (doctor is null)
            return NotFound();

        _doctors.Remove(doctor);

        
        return NoContent();
    }
}