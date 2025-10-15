using CoreBusiness.DTO.Auth;
using CoreBusiness.Model;

namespace CoreBusiness.DTO.Users;

public static class UserMappings
{
    public static User ToEntity(this RegisterUserDto dto)
    {
        return new User
        {
            Id = $"u_{Guid.NewGuid()}",
            Name = dto.Name,
            Email = dto.Email,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
