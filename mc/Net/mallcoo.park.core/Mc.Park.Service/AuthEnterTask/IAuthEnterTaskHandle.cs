using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public interface IAuthEnterTaskHandle
    {
        Task<Tuple<bool, string>> EventHandle(AuthChannelsEnterNodeTask authChannelsEnterNodeTask);
    }

}
