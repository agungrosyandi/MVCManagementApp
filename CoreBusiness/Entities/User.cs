using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreBusiness.Model;

public sealed class User
{
    public string Id { get; set; }

    public string Email { get; set; }

    public string Name { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public string IdentityId { get; set; }
}
