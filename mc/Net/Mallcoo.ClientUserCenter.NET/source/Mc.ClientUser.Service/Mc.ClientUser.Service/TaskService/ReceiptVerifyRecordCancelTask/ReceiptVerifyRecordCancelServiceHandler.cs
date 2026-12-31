using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.ReceiptVerifyRecordCancelTask
{
    public class ReceiptVerifyRecordCancelServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<ReceiptVerifyRecordCancelServiceHandler> _instance = new Lazy<ReceiptVerifyRecordCancelServiceHandler>(() => new ReceiptVerifyRecordCancelServiceHandler("ReceiptVerifyRecordCancelService"));

        public static ReceiptVerifyRecordCancelServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ReceiptVerifyRecordCancelServiceHandler(string serverName)
            : base(serverName, 30 * 1000)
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
            ReceiptVerifyRecordCancelService.ReceiptVerifyRecordCancelJob().Wait();
        }
    }
}
