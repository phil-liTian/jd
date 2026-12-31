using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.MallCardUpDeTask
{
    public class MallCardDeServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<MallCardDeServiceHandler> _instance = new Lazy<MallCardDeServiceHandler>(() => new MallCardDeServiceHandler("MallCardDeService"));

        public static MallCardDeServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private MallCardDeServiceHandler(string serverName)
            : base(serverName, 3600 * 1000)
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
        {

        }

        private void ProcessJob()
        {
            //卡上降级处理服务
            MallCardDeService.MallCardDeJob().Wait();
            //MallCardDeService.MallCardUpJob().Wait();
        }
    }
}
