using Mc.ClientUser.Service.TaskService.ReceiptVerifyTask;
using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.ReceiptVerifyTask
{
    public class RVTaskAddServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<RVTaskAddServiceHandler> _instance = new Lazy<RVTaskAddServiceHandler>(() => new RVTaskAddServiceHandler("RVTaskAddService"));

        public static RVTaskAddServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private RVTaskAddServiceHandler(string serverName)
            : base(serverName,500)
        { }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            RVTaskAddService.RVTaskAddJob().Wait();
        }
        protected override Action StopCheckAction
        {
            get
            {
                return StopCheckJob;
            }
        }
        private void StopCheckJob()
        {

        }
    }
}
