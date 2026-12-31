using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business
{
    public interface ILitelog
    {
        void LogInfo(object message, string type, string source);

        void LogError(object message, string type, string source);
    }
}
