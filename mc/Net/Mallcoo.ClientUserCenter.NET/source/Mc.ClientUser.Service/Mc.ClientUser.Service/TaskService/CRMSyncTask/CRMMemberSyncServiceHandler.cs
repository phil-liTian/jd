using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.CRMSyncTask
{
    public class CRMMemberSyncServiceHandler : Handle
    {

        #region GetInstance

        private static Lazy<CRMMemberSyncServiceHandler> _instance = new Lazy<CRMMemberSyncServiceHandler>(() => new CRMMemberSyncServiceHandler("CRMMemberSyncService"));

        public static CRMMemberSyncServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private CRMMemberSyncServiceHandler(string serverName)
            : base(serverName)
        { }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            //CRMSyncService.MemberJob().Wait();
            CRMSyncService.MallCardUpdateJob().Wait();
        }
        protected override Action StopCheckAction
        {
            get { return StopCheckJob; }
        }


        private void StopCheckJob()
        {
            CRMSyncService.CheckTaskPollIsOver().Wait();
        }
    }
}
