using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business.Cache
{
    public interface ILockDistribute : IDisposable
    {
        bool GetLockResult();
    }

}
