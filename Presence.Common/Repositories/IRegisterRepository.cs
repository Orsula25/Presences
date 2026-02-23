using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presence.Common.Repositories
{
    internal interface IRegisterRepository<TRegister> : ICRUDRepository<TRegister, int>
    {
    }
}
