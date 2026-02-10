using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.IdentityModule
{
    public record UserResultDto(string Id, string FullName, string Email, string UserType, string Token)
    {

    }
}
