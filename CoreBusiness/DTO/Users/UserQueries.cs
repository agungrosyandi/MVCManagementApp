using System.Linq.Expressions;
using CoreBusiness.Model;

namespace CoreBusiness.DTO.Users;

public static class UserQueries
{
    public static Expression<Func<User, UserDto>> ProjectToDo()
    {
        return u => new UserDto
        {
            Id = u.Id,
            Email = u.Email,
            Name = u.Name,
            CreatedAtUtc = u.CreatedAtUtc,
            UpdatedAtUtc = u.UpdatedAtUtc,
        };
    }
}
