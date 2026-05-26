using Microsoft.AspNetCore.Mvc;
using TrainingApi.Models;
using TrainingApi.Services;

namespace TrainingApi.Controllers;

[ApiController]
[Route("api/trainings")]
public class TrainingsController : ControllerBase
{
    private readonly ITrainingService _service;

    public TrainingsController(ITrainingService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Training>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Training>> GetById(Guid id)
    {
        var training = await _service.GetByIdAsync(id);
        if (training is null) return NotFound();
        return Ok(training);
    }

    [HttpPost]
    public async Task<ActionResult<Training>> Create(Training training)
    {
        try
        {
            var created = await _service.CreateAsync(training);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Training training)
    {
        var updated = await _service.UpdateAsync(id, training);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, TrainingStatus status)
    {
        var changed = await _service.ChangeStatusAsync(id, status);
        if (!changed) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}