using MediatR;

namespace PersonDirectory.Application.Features.Persons.Commands.UpdatePersonPicture;

public sealed record UpdatePersonPictureCommand(int Id, string RelativePath) : IRequest;