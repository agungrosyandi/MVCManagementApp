using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreBusiness.DTO.Users;
public sealed record UserDto
{
    public required string Id { get; set; }

    public required string Email { get; set; }

    public required string Name { get; set; }

    public required DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}
