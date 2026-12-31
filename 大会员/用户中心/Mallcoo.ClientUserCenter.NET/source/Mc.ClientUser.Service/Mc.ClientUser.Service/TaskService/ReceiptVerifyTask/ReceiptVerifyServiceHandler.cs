using Mc.ClientUser.Service.TaskService.ReceiptVerifyTask;
using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.MallCardUpDeTask
{
    public class ReceiptVerifyServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<ReceiptVerifyServiceHandler> _instance = new Lazy<ReceiptVerifyServiceHandler>(() => new ReceiptVerifyServiceHandler("ReceiptVerifyService"));

        public static ReceiptVerifyServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ReceiptVerifyServiceHandler(string serverName)
            : base(serverName)
        { }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            //卡上升级处理服务
            ReceiptVerifyService.ReceiptVerifyJob().Wait();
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
