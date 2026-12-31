using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.UserStaticTask
{
    public class UserStaticServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<UserStaticServiceHandler> _instance = new Lazy<UserStaticServiceHandler>(() => new UserStaticServiceHandler("UserStaticService"));

        public static UserStaticServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private UserStaticServiceHandler(string serverName)
            : base(serverName,3600*1000)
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
            UserStaticService.UserStaticJob().Wait();
        }
    }
}
