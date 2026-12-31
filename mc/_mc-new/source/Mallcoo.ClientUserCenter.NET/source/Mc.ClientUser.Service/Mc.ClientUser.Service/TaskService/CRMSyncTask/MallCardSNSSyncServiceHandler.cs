using System;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.Service.TaskService.CRMSyncTask
{
    public class MallCardSNSSyncServiceHandler : Handle
    {

        #region GetInstance

        private static Lazy<MallCardSNSSyncServiceHandler> _instance = new Lazy<MallCardSNSSyncServiceHandler>(() => new MallCardSNSSyncServiceHandler("MallCardSNSSyncService"));

        public static MallCardSNSSyncServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private MallCardSNSSyncServiceHandler(string serverName)
            : base(serverName)
        { }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            //CRMSyncService.MemberJob().Wait();
            CRMSyncService.MallCardSNSJob().Wait();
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

