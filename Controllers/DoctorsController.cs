using hospital.Models;
using Microsoft.AspNetCore.Mvc;

namespace hospital.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private static readonly List<Doctor> _doctors = new()
{
    new Doctor { Id = 1, FullName = "Иванов Иван Иванович", Specialization = "Терапевт", Cabinet = "101" },
    new Doctor { Id = 2, FullName = "Петрова Анна Сергеевна", Specialization = "Кардиолог", Cabinet = "205" },
    new Doctor { Id = 3, FullName = "Сидоров Олег Петрович", Specialization = "Невролог", Cabinet = "310" },
    new Doctor { Id = 4, FullName = "Смирнова Елена Викторовна", Specialization = "Психиатр", Cabinet = "405" },
    new Doctor { Id = 5, FullName = "Кузнецов Дмитрий Андреевич", Specialization = "Нарколог", Cabinet = "407" },
    new Doctor { Id = 6, FullName = "Попова Ольга Игоревна", Specialization = "Стоматолог", Cabinet = "112" },
    new Doctor { Id = 7, FullName = "Васильев Артем Сергеевич", Specialization = "Хирург", Cabinet = "203" },
    new Doctor { Id = 8, FullName = "Михайлова Ирина Олеговна", Specialization = "Офтальмолог", Cabinet = "308" },
    new Doctor { Id = 9, FullName = "Федоров Павел Дмитриевич", Specialization = "ЛОР", Cabinet = "210" },
    new Doctor { Id = 10, FullName = "Никитина Светлана Юрьевна", Specialization = "Дерматолог", Cabinet = "301" }
};

    [HttpGet]
    public IActionResult GetDoctors()
    {
        return Ok(_doctors);
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? specialization)
    {
        if (string.IsNullOrWhiteSpace(specialization))
            return Ok(_doctors);

        var result = _doctors
            .Where(d => d.Specialization.Contains(specialization, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(result);
    }
}