using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.UserBonusClearTask
{
    public class UserBonusClearServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<UserBonusClearServiceHandler> _instance = new Lazy<UserBonusClearServiceHandler>(() => new UserBonusClearServiceHandler("UserBonusClearService"));

        public static UserBonusClearServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private UserBonusClearServiceHandler(string serverName)
            : base(serverName, 300 * 1000)
        { }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }
        protected override Action StopCheckAction
        {
            get
            {
                return StopCheckJob;
            }
        }
        private void StopCheckJob()
        { }

        private void ProcessJob()
        {
            UserBonusClearService.UserBonusClearJob().Wait();
        }
    }
}
