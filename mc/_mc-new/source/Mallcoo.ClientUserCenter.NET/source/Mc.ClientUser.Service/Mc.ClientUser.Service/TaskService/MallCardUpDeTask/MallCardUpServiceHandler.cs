using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.MallCardUpDeTask
{
    public class MallCardUpServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<MallCardUpServiceHandler> _instance = new Lazy<MallCardUpServiceHandler>(() => new MallCardUpServiceHandler("MallCardUpService"));

        public static MallCardUpServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private MallCardUpServiceHandler(string serverName)
            : base(serverName, 1 * 1000)
        { }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            //卡上升级处理服务
            MallCardUpService.MallCardUpJob().Wait();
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
