using Mc.ClientUser.Service.TaskService.MallCardUpDeTask;
using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.CRMSyncTask
{
    public class CRMSyncServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<CRMSyncServiceHandler> _instance 
            = new Lazy<CRMSyncServiceHandler>(() 
                => new CRMSyncServiceHandler("CRMSyncService", GetDelayMilliseconds("DelayMilliseconds")));

        public static CRMSyncServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        private static int GetDelayMilliseconds(string key)
        {
            try
            {
                var value = ConfigurationManager.AppSettings.Get(key);
                if (value == null)
                {
                    return 1;
                }
                return int.TryParse(value, out var delayMilliseconds) && delayMilliseconds > 0 ? delayMilliseconds : 1;
            }
            catch
            {
                return 1;
            }
        }
        #endregion

        private CRMSyncServiceHandler(string serverName, int intervalMilliseconds = 1)
            : base(serverName, intervalMilliseconds)
        { }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            CRMSyncService.InitIncludeAndExcludeMallIds();
            CRMSyncService.MemberJob().Wait();
            //CRMSyncService.MallCardUpdateJob().Wait();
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