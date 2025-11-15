using PersonDirectory.Application.Common;
using PersonDirectory.Application.DTOs;

namespace PersonDirectory.Application.Services;

public interface IPersonService
{
    Task<int> CreateAsync(PersonCreateDto dto, CancellationToken ct = default);

    Task UpdateAsync(int id, PersonUpdateDto dto, CancellationToken ct = default);

    Task UpdatePictureAsync(int id, string relativePath, CancellationToken ct = default);

    Task AddRelationAsync(int id, AddRelationDto dto, CancellationToken ct = default);

    Task RemoveRelationAsync(int id, AddRelationDto dto, CancellationToken ct = default);

    Task DeleteAsync(int id, CancellationToken ct = default);

    Task<PersonDetailsDto?> GetByIdAsync(int id, CancellationToken ct = default);

    PagedResult<PersonListItemDto> Search(PersonSearchFilterDto filter);

    List<PersonRelationsReportItemDto> GetRelationsReport();
}