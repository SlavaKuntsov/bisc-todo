using SharedLibrary.Domain.Enums;

namespace Auth.Application.Dtos;

public record UserRoleDto(Guid Id, Role Role);