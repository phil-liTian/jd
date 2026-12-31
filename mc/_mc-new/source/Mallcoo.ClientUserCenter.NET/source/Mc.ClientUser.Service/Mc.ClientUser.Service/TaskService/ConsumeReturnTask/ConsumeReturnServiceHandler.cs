using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.ConsumeReturnTask
{
    public class ConsumeReturnServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<ConsumeReturnServiceHandler> _instance = new Lazy<ConsumeReturnServiceHandler>(() => new ConsumeReturnServiceHandler("UserStaticService"));

        public static ConsumeReturnServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ConsumeReturnServiceHandler(string serverName)
            : base(serverName, 60 * 1000)
        { }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            ConsumeReturnService.ConsumeReturn().Wait();
        }
    }
}
