using MediatR;
using Microsoft.AspNetCore.Mvc;
using PersonDirectory.Application.Common;
using PersonDirectory.Application.DTOs;
using PersonDirectory.Application.Features.Persons.Commands;
using PersonDirectory.Application.Features.Persons.Commands.AddPersonRelation;
using PersonDirectory.Application.Features.Persons.Commands.CreatePerson;
using PersonDirectory.Application.Features.Persons.Commands.DeletePerson;
using PersonDirectory.Application.Features.Persons.Commands.UpdatePerson;
using PersonDirectory.Application.Features.Persons.Commands.UpdatePersonPicture;
using PersonDirectory.Application.Services;

namespace PersonDirectory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonsController(
    IMediator mediator,
    IPersonService service,
    IWebHostEnvironment env) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PersonListItemDto>), StatusCodes.Status200OK)]
    public ActionResult<PagedResult<PersonListItemDto>> GetAll([FromQuery] PersonSearchFilterDto filter)
        => Ok(service.Search(filter));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PersonDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonDetailsDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await service.GetByIdAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet("report/relations")]
    [ProducesResponseType(typeof(List<PersonRelationsReportItemDto>), StatusCodes.Status200OK)]
    public ActionResult<List<PersonRelationsReportItemDto>> GetRelationsReport()
        => Ok(service.GetRelationsReport());

    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    public async Task<ActionResult<int>> Create([FromBody] PersonCreateDto dto, CancellationToken ct)
    {
        var id = await mediator.Send(new CreatePersonCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(int id, [FromBody] PersonUpdateDto dto, CancellationToken ct)
    {
        await mediator.Send(new UpdatePersonCommand(id, dto), ct);
        return NoContent();
    }

    [HttpPost("{id:int}/picture")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UploadPicture(int id, IFormFile? file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest("Invalid file");

        var root = env.WebRootPath;
        if (string.IsNullOrWhiteSpace(root))
            root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        var folder = Path.Combine(root, "uploads", "persons");
        Directory.CreateDirectory(folder);

        var person = await service.GetByIdAsync(id, ct);
        if (person is null)
            return NotFound();

        if (!string.IsNullOrWhiteSpace(person.PicturePath))
        {
            var oldFullPath = Path.Combine(root, person.PicturePath.Replace("/", "\\"));
            if (System.IO.File.Exists(oldFullPath))
            {
                System.IO.File.Delete(oldFullPath);
            }
        }

        var ext = Path.GetExtension(file.FileName);
        var fileName = $"{id}_{Guid.NewGuid():N}{ext}";
        var path = Path.Combine(folder, fileName);

        await using var stream = System.IO.File.Create(path);
        await file.CopyToAsync(stream, ct);

        var relative = Path.Combine("uploads", "persons", fileName).Replace("\\", "/");

        await mediator.Send(new UpdatePersonPictureCommand(id, relative), ct);

        return NoContent();
    }

    [HttpPost("{id:int}/relations")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AddRelation(int id, [FromBody] AddRelationDto dto, CancellationToken ct)
    {
        await mediator.Send(new AddPersonRelationCommand(id, dto), ct);
        return NoContent();
    }

    [HttpDelete("{id:int}/relations")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveRelation(int id, [FromBody] AddRelationDto dto, CancellationToken ct)
    {
        await mediator.Send(new RemovePersonRelationCommand(id, dto), ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeletePersonCommand(id), ct);
        return NoContent();
    }
}
