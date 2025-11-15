using MediatR;
using PersonDirectory.Application.DTOs;

namespace PersonDirectory.Application.Features.Persons.Commands.AddPersonRelation;

public sealed record AddPersonRelationCommand(int Id, AddRelationDto Dto) : IRequest;