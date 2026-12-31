using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Util
{
    public class BZLog : Mallcoo.BzLog.Interfaces.ILogger
    {
        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            var a = errorMessage;
        }
    }
}
