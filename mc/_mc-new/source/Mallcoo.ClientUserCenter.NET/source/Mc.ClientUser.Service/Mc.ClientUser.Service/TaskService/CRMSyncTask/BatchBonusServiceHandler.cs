using System;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.Service.TaskService.CRMSyncTask
{
    public class BatchBonusServiceHandler : Handle
    {

        #region GetInstance

        private static Lazy<BatchBonusServiceHandler> _instance = new Lazy<BatchBonusServiceHandler>(() => new BatchBonusServiceHandler("BatchBonusService"));

        public static BatchBonusServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private BatchBonusServiceHandler(string serverName)
            : base(serverName)
        {
            this.intervalMilliseconds = int.Parse(System.Configuration.ConfigurationManager.AppSettings["HF_interval"].ToString());
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            //CRMSyncService.MemberJob().Wait();
            BatchBonusService.BatchBonusJob().Wait();
        }
        protected override Action StopCheckAction
        {
            get { return StopCheckJob; }
        }


        private void StopCheckJob()
        {
            BatchBonusService.CheckTaskPollIsOver().Wait();
        }
    }
}

