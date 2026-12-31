using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util.LogUtil
{
    public class Pipeline
    {
        public static Object GetCurrentContext()
        {
            var result = Thread.CurrentContext.ContextProperties;
            return "";
        }

        public static void SetCurrentContext(MallcooContext context)
        {
            Thread.CurrentContext.SetProperty(context);
        }
    }

    public class MallcooContext : IContextProperty
    {
        public string Name => throw new NotImplementedException();

        public void Freeze(Context newContext)
        {
            throw new NotImplementedException();
        }

        public bool IsNewContextOK(Context newCtx)
        {
            throw new NotImplementedException();
        }
    }
}
