using Microsoft.AspNetCore.Mvc;
using Student.Models;
using Student.Services;

namespace Student.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeacherController(ITeacherService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<Teacher>(StatusCodes.Status201Created)]
    public async Task<ActionResult<Teacher>> Create(Teacher teacher, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(teacher, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<Teacher>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Teacher>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<Teacher>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Teacher>> GetById(int id, CancellationToken cancellationToken)
    {
        var teacher = await service.GetByIdAsync(id, cancellationToken);
        return teacher is null ? NotFound() : Ok(teacher);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, Teacher teacher, CancellationToken cancellationToken) =>
        await service.UpdateAsync(id, teacher, cancellationToken) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        await service.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
